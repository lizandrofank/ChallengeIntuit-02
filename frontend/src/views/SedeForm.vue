<template>
  <div class="card" style="max-width: 560px">
    <FeedbackDialog
      :visible="feedback.visible"
      :type="feedback.type"
      :title="feedback.title"
      :message="feedback.message"
      :confirm-label="feedback.confirmLabel"
      :cancel-label="feedback.cancelLabel"
      @confirm="confirmarGuardado"
      @close="cerrarFeedback"
    />

    <h2>{{ esEdicion ? 'Editar sede' : 'Nueva Sede' }}</h2>
    <p v-if="cargando">Cargando sede...</p>
    <form v-else novalidate @submit.prevent="solicitarGuardado">
      <div class="form-group">
        <label for="nombre">Nombre</label>
        <input
          id="nombre"
          v-model="form.nombre"
          type="text"
          placeholder="Sede Centro"
          required
          :aria-invalid="Boolean(errores.nombre)"
          aria-describedby="nombre-error"
          @input="limpiarError('nombre')"
        />
        <small v-if="errores.nombre" id="nombre-error" class="field-error" role="alert">{{ errores.nombre }}</small>
      </div>

      <div class="form-group">
        <label for="direccion">Dirección</label>
        <input
          id="direccion"
          v-model="form.direccion"
          type="text"
          placeholder="Av. Corrientes 1234"
          required
          :aria-invalid="Boolean(errores.direccion)"
          aria-describedby="direccion-error"
          @input="limpiarError('direccion')"
        />
        <small v-if="errores.direccion" id="direccion-error" class="field-error" role="alert">{{ errores.direccion }}</small>
      </div>

      <div class="form-actions">
        <router-link class="button-secondary" to="/sedes">Cancelar</router-link>
        <button type="submit">{{ esEdicion ? 'Actualizar sede' : 'Crear sede' }}</button>
      </div>
    </form>
  </div>
</template>

<script>
import { sedesApi } from '../services/api'
import FeedbackDialog from '../components/FeedbackDialog.vue'

export default {
  name: 'SedeForm',
  components: { FeedbackDialog },
  data() {
    return {
      cargando: false,
      form: { nombre: '', direccion: '' },
      errores: { nombre: '', direccion: '' },
      feedback: {
        visible: false,
        type: 'info',
        title: '',
        message: '',
        confirmLabel: 'Sí, continuar',
        cancelLabel: 'No, volver'
      },
      irASedesAlCerrar: false
    }
  },
  computed: {
    esEdicion() {
      return Boolean(this.$route.params.id)
    }
  },
  async mounted() {
    if (!this.esEdicion) return

    this.cargando = true
    try {
      const res = await sedesApi.getById(this.$route.params.id)
      this.form = {
        nombre: res.data.nombre ?? '',
        direccion: res.data.direccion ?? ''
      }
    } catch (error) {
      this.mostrarFeedback('error', 'No se pudo cargar la sede', this.mensajeError(error))
    } finally {
      this.cargando = false
    }
  },
  methods: {
    validarObligatorios() {
      this.errores = {
        nombre: this.form.nombre.trim() ? '' : 'Ingresá el nombre de la sede.',
        direccion: this.form.direccion.trim() ? '' : 'Ingresá la dirección de la sede.'
      }
      return Object.values(this.errores).some(Boolean)
    },
    limpiarError(campo) {
      if (this.form[campo].trim()) this.errores[campo] = ''
    },
    solicitarGuardado() {
      if (this.validarObligatorios()) return

      this.irASedesAlCerrar = false
      this.mostrarFeedback(
        'confirm',
        this.esEdicion ? '¿Actualizar sede?' : '¿Confirmar alta?',
        this.esEdicion
          ? `Se actualizarán los datos de ${this.form.nombre.trim()}. ¿Querés continuar?`
          : `Se dará de alta la sede ${this.form.nombre.trim()}. ¿Querés continuar?`
      )
    },
    async confirmarGuardado() {
      if (this.validarObligatorios()) return

      const datos = {
        nombre: this.form.nombre.trim(),
        direccion: this.form.direccion.trim()
      }

      try {
        if (this.esEdicion) {
          await sedesApi.update(this.$route.params.id, datos)
          this.mostrarFeedback('success', 'Sede actualizada', 'Los datos se actualizaron correctamente.')
        } else {
          await sedesApi.create(datos)
          this.mostrarFeedback('success', 'Sede creada', 'La sede se registró correctamente.')
        }
        this.irASedesAlCerrar = true
      } catch (error) {
        this.mostrarFeedback(
          'error',
          this.esEdicion ? 'No se pudo actualizar la sede' : 'No se pudo crear la sede',
          this.mensajeError(error)
        )
      }
    },
    cerrarFeedback() {
      this.feedback.visible = false
      if (this.irASedesAlCerrar) this.$router.push('/sedes')
    },
    mensajeError(error) {
      const respuesta = error.response?.data
      if (respuesta?.mensaje) return respuesta.mensaje
      if (respuesta?.message) return respuesta.message
      if (respuesta?.errors && typeof respuesta.errors === 'object') {
        return Object.values(respuesta.errors).flat().join('\n')
      }
      return error.message || 'Ocurrió un error inesperado. Intentá nuevamente.'
    },
    mostrarFeedback(type, title, message) {
      this.feedback = {
        visible: true,
        type,
        title,
        message,
        confirmLabel: 'Sí, continuar',
        cancelLabel: 'No, volver'
      }
    }
  }
}
</script>

<style scoped>
.form-actions {
  display: flex;
  justify-content: flex-end;
  gap: 10px;
  margin-top: 24px;
}
.button-secondary {
  display: inline-flex;
  align-items: center;
  min-height: 40px;
  box-sizing: border-box;
  padding: 9px 16px;
  border-radius: 8px;
  background: #eef1f5;
  color: #394456;
  font-size: 14px;
  font-weight: 600;
  text-decoration: none;
}
.field-error {
  display: block;
  margin-top: 6px;
  color: #d32f2f;
  font-size: 12px;
}
input[aria-invalid="true"] {
  border-color: #d32f2f;
}
</style>
