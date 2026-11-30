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

    <h2>Editar profesional</h2>
    <p v-if="cargando">Cargando profesional...</p>
    <form v-else novalidate @submit.prevent="solicitarActualizacion">
      <div class="form-group">
        <label for="nombreCompleto">Nombre completo</label>
        <input
          id="nombreCompleto"
          v-model="form.nombreCompleto"
          type="text"
          placeholder="Dra. Laura Gómez"
          required
          :aria-invalid="Boolean(errores.nombreCompleto)"
          aria-describedby="nombreCompleto-error"
          @input="limpiarError('nombreCompleto')"
        />
        <small v-if="errores.nombreCompleto" id="nombreCompleto-error" class="field-error" role="alert">{{ errores.nombreCompleto }}</small>
      </div>

      <div class="form-group">
        <label for="especialidad">Especialidad</label>
        <input
          id="especialidad"
          v-model="form.especialidad"
          type="text"
          placeholder="Neurología"
          required
          :aria-invalid="Boolean(errores.especialidad)"
          aria-describedby="especialidad-error"
          @input="limpiarError('especialidad')"
        />
        <small v-if="errores.especialidad" id="especialidad-error" class="field-error" role="alert">{{ errores.especialidad }}</small>
      </div>

      <div class="form-group">
        <label for="sedeId">Sede</label>
        <select id="sedeId" v-model="form.sedeId" required :aria-invalid="Boolean(errores.sedeId)" aria-describedby="sedeId-error" @change="limpiarError('sedeId')">
          <option value="">Seleccioná una sede</option>
          <option v-for="sede in sedes" :key="sede.id" :value="sede.id">
            {{ sede.nombre }}{{ sede.direccion ? ' — ' + sede.direccion : '' }}
          </option>
        </select>
        <small v-if="errores.sedeId" id="sedeId-error" class="field-error" role="alert">{{ errores.sedeId }}</small>
        <small v-if="!sedes.length" class="help-text">No hay sedes disponibles para asignar.</small>
      </div>

      <div class="form-actions">
        <router-link class="button-secondary" to="/profesionales">Cancelar</router-link>
        <button type="submit" :disabled="cargando || !sedes.length">Actualizar profesional</button>
      </div>
    </form>
  </div>
</template>

<script>
import { profesionalesApi, sedesApi } from '../services/api'
import FeedbackDialog from '../components/FeedbackDialog.vue'

export default {
  name: 'ProfesionalEditar',
  components: { FeedbackDialog },
  data() {
    return {
      cargando: true,
      sedes: [],
      form: {
        nombreCompleto: '',
        especialidad: '',
        sedeId: ''
      },
      errores: { nombreCompleto: '', especialidad: '', sedeId: '' },
      feedback: {
        visible: false,
        type: 'info',
        title: '',
        message: '',
        confirmLabel: 'Sí, continuar',
        cancelLabel: 'No, volver'
      },
      irAProfesionalesAlCerrar: false
    }
  },
  async mounted() {
    try {
      const [profesionalRes, sedesRes] = await Promise.all([
        profesionalesApi.getById(this.$route.params.id),
        sedesApi.getAll()
      ])
      const profesional = profesionalRes.data
      this.sedes = sedesRes.data
      this.form = {
        nombreCompleto: profesional.nombreCompleto ?? '',
        especialidad: profesional.especialidad ?? '',
        sedeId: profesional.sedeId ?? profesional.sede?.id ?? ''
      }
    } catch (error) {
      this.mostrarFeedback('error', 'No se pudieron cargar los datos', this.mensajeError(error))
    } finally {
      this.cargando = false
    }
  },
  methods: {
    solicitarActualizacion() {
      if (this.validarObligatorios()) return

      this.irAProfesionalesAlCerrar = false
      this.mostrarFeedback(
        'confirm',
        '¿Actualizar profesional?',
        `Se actualizarán los datos de ${this.form.nombreCompleto.trim()}. ¿Querés continuar?`
      )
    },
    validarObligatorios() {
      this.errores = {
        nombreCompleto: this.form.nombreCompleto.trim() ? '' : 'Ingresá el nombre completo del profesional.',
        especialidad: this.form.especialidad.trim() ? '' : 'Ingresá la especialidad del profesional.',
        sedeId: this.form.sedeId ? '' : 'Seleccioná la sede del profesional.'
      }
      return Object.values(this.errores).some(Boolean)
    },
    limpiarError(campo) {
      if (String(this.form[campo]).trim()) this.errores[campo] = ''
    },
    async confirmarActualizacion() {
      if (this.validarObligatorios()) return

      try {
        await profesionalesApi.update(this.$route.params.id, {
          nombreCompleto: this.form.nombreCompleto.trim(),
          especialidad: this.form.especialidad.trim(),
          sedeId: Number(this.form.sedeId)
        })
        this.irAProfesionalesAlCerrar = true
        this.mostrarFeedback('success', 'Profesional actualizado', 'Los datos se actualizaron correctamente.')
      } catch (error) {
        this.mostrarFeedback('error', 'No se pudo actualizar el profesional', this.mensajeError(error))
      }
    },
    cerrarFeedback() {
      this.feedback.visible = false
      if (this.irAProfesionalesAlCerrar) this.$router.push('/profesionales')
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
.help-text {
  display: block;
  margin-top: 6px;
  color: #666;
  font-size: 12px;
}
.field-error {
  display: block;
  margin-top: 6px;
  color: #d32f2f;
  font-size: 12px;
}
input[aria-invalid="true"],
select[aria-invalid="true"] {
  border-color: #d32f2f;
}
</style>
