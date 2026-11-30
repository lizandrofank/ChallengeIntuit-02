<template>
  <div class="card" style="max-width: 560px">
    <FeedbackDialog
      :visible="feedback.visible"
      :type="feedback.type"
      :title="feedback.title"
      :message="feedback.message"
      :confirm-label="feedback.confirmLabel"
      :cancel-label="feedback.cancelLabel"
      @confirm="confirmarActualizacion"
      @close="cerrarFeedback"
    />

    <h2>Editar afiliado</h2>
    <p v-if="cargando">Cargando afiliado...</p>

    <form v-else @submit.prevent="solicitarActualizacion">
      <div class="form-group">
        <label>Nombre completo</label>
        <input v-model="form.nombreCompleto" type="text" placeholder="Juan Carlos Pérez" required />
      </div>

      <div class="form-group">
        <label>DNI</label>
        <input v-model="form.dni" type="text" inputmode="numeric" placeholder="30123456" required />
      </div>

      <div class="form-group">
        <label>Email</label>
        <input v-model="form.email" type="email" placeholder="juan.carlos@email.com" />
      </div>

      <div class="form-group">
        <label>Teléfono</label>
        <input v-model="form.telefono" type="tel" placeholder="1198765432" />
      </div>

      <div class="form-group">
        <label>Plan</label>
        <input v-model="form.plan" type="text" placeholder="Plan Integral" />
      </div>

      <div class="form-actions">
        <router-link class="button-secondary" to="/afiliados">Cancelar</router-link>
        <button type="submit">Actualizar afiliado</button>
      </div>
    </form>
  </div>
</template>

<script>
import { afiliadosApi } from '../services/api'
import FeedbackDialog from '../components/FeedbackDialog.vue'

export default {
  name: 'AfiliadoEditar',
  components: { FeedbackDialog },
  data() {
    return {
      cargando: true,
      form: {
        nombreCompleto: '',
        dni: '',
        email: '',
        telefono: '',
        plan: ''
      },
      feedback: {
        visible: false,
        type: 'info',
        title: '',
        message: '',
        confirmLabel: 'Sí, continuar',
        cancelLabel: 'No, volver'
      },
      irAAfiliadosAlCerrar: false
    }
  },
  async mounted() {
    try {
      const res = await afiliadosApi.getById(this.$route.params.id)
      this.form = {
        nombreCompleto: res.data.nombreCompleto ?? '',
        dni: res.data.dni ?? '',
        email: res.data.email ?? '',
        telefono: res.data.telefono ?? '',
        plan: res.data.plan ?? ''
      }
    } catch (error) {
      this.mostrarFeedback('error', 'No se pudo cargar el afiliado', this.mensajeError(error))
    } finally {
      this.cargando = false
    }
  },
  methods: {
    solicitarActualizacion() {
      const errorValidacion = this.validarObligatorios()
      if (errorValidacion) {
        this.mostrarFeedback('warning', 'Campos obligatorios', errorValidacion)
        return
      }

      this.irAAfiliadosAlCerrar = false
      this.mostrarFeedback(
        'confirm',
        '¿Actualizar afiliado?',
        `Se actualizarán los datos de ${this.form.nombreCompleto.trim()}. ¿Querés continuar?`
      )
    },
    validarObligatorios() {
      if (!this.form.nombreCompleto.trim()) return 'El nombre del afiliado es obligatorio.'
      if (!this.form.dni.trim()) return 'El DNI del afiliado es obligatorio.'
      return ''
    },
    async confirmarActualizacion() {
      const errorValidacion = this.validarObligatorios()
      if (errorValidacion) {
        this.mostrarFeedback('warning', 'Campos obligatorios', errorValidacion)
        return
      }

      try {
        const datosActualizados = {
          nombreCompleto: this.form.nombreCompleto.trim(),
          dni: this.form.dni.trim(),
          email: this.form.email.trim(),
          telefono: this.form.telefono.trim(),
          plan: this.form.plan.trim()
        }

        await afiliadosApi.update(this.$route.params.id, datosActualizados)

        const consultaActualizada = await afiliadosApi.getById(this.$route.params.id)
        const planGuardado = consultaActualizada.data.plan?.trim()
        if (planGuardado !== datosActualizados.plan) {
          this.mostrarFeedback(
            'warning',
            'Plan no actualizado',
            `El backend no guardó el plan «${datosActualizados.plan}». Revisá la implementación del PUT /Afiliados/${this.$route.params.id}.`
          )
          return
        }

        this.irAAfiliadosAlCerrar = true
        this.mostrarFeedback('success', 'Afiliado actualizado', 'Los datos se actualizaron correctamente.')
      } catch (error) {
        this.mostrarFeedback('error', 'No se pudo actualizar el afiliado', this.mensajeError(error))
      }
    },
    cerrarFeedback() {
      this.feedback.visible = false
      if (this.irAAfiliadosAlCerrar) this.$router.push('/afiliados')
    },
    mensajeError(error) {
      const respuesta = error.response?.data
      if (respuesta?.mensaje) return respuesta.mensaje
      if (respuesta?.message) return respuesta.message
      if (respuesta?.errors && typeof respuesta.errors === 'object') {
        return Object.values(respuesta.errors).flat().join('\n')
      }
      return 'Ocurrió un error inesperado. Intentá nuevamente.'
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
</style>
