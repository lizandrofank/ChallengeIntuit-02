<template>
  <div class="card" style="max-width: 560px">
    <FeedbackDialog
      :visible="feedback.visible"
      :type="feedback.type"
      :title="feedback.title"
      :message="feedback.message"
      @confirm="confirmarCreacion"
      @close="cerrarFeedback"
    />
    <h2>Nueva consulta</h2>
    <form novalidate @submit.prevent="guardar">
      <div class="form-group">
        <label for="afiliadoId">Afiliado</label>
        <select id="afiliadoId" v-model="form.afiliadoId" required :aria-invalid="Boolean(errores.afiliadoId)" aria-describedby="afiliadoId-error" @change="limpiarError('afiliadoId')">
          <option value="">Seleccioná un afiliado</option>
          <option v-for="a in afiliados" :key="a.id" :value="a.id">
            {{ a.nombreCompleto }} — DNI {{ a.dni }}
          </option>
        </select>
        <small v-if="errores.afiliadoId" id="afiliadoId-error" class="field-error" role="alert">{{ errores.afiliadoId }}</small>
      </div>
      <div class="form-group">
        <label for="profesionalId">Profesional</label>
        <select id="profesionalId" v-model="form.profesionalId" required :aria-invalid="Boolean(errores.profesionalId)" aria-describedby="profesionalId-error" @change="limpiarError('profesionalId')">
          <option value="">Seleccioná un profesional</option>
          <option v-for="p in profesionales" :key="p.id" :value="p.id">
            {{ p.nombreCompleto }} — {{ p.especialidad }}
          </option>
        </select>
        <small v-if="errores.profesionalId" id="profesionalId-error" class="field-error" role="alert">{{ errores.profesionalId }}</small>
      </div>
      <div class="form-group">
        <label>Modalidad</label>
        <select v-model="form.modalidad">
          <option value="Presencial">Presencial</option>
          <option value="Virtual">Virtual</option>
        </select>
      </div>
      <div class="form-group">
        <label for="fechaHora">Fecha y hora</label>
        <input id="fechaHora" type="datetime-local" v-model="form.fechaHora" required :aria-invalid="Boolean(errores.fechaHora)" aria-describedby="fechaHora-error" @input="limpiarError('fechaHora')" />
        <small v-if="errores.fechaHora" id="fechaHora-error" class="field-error" role="alert">{{ errores.fechaHora }}</small>
      </div>
      <div class="form-group">
        <label>Motivo</label>
        <input type="text" v-model="form.motivo" placeholder="Motivo de la consulta" />
      </div>
      <button type="submit">Confirmar consulta</button>
    </form>
  </div>
</template>

<script>
import { consultasApi, afiliadosApi, profesionalesApi } from '../services/api'
import FeedbackDialog from '../components/FeedbackDialog.vue'

export default {
  name: 'ConsultaNueva',
  components: { FeedbackDialog },
  data() {
    return {
      form: {
        afiliadoId: '',
        profesionalId: '',
        modalidad: 'Presencial',
        fechaHora: '',
        motivo: ''
      },
      afiliados: [],
      profesionales: [],
      errores: { afiliadoId: '', profesionalId: '', fechaHora: '' },
      feedback: { visible: false, type: 'info', title: '', message: '' },
      irAConsultasAlCerrar: false
    }
  },
  async mounted() {
    try {
      const [aRes, pRes] = await Promise.all([afiliadosApi.getAll(), profesionalesApi.getAll()])
      this.afiliados = aRes.data
      this.profesionales = pRes.data
    } catch (error) {
      this.mostrarFeedback('error', 'No se pudieron cargar los datos', this.mensajeError(error))
    }
  },
  methods: {
    guardar() {
      if (this.validarObligatorios()) return

      this.irAConsultasAlCerrar = false
      this.mostrarFeedback('confirm', '¿Confirmar consulta?', 'Se enviará la solicitud de consulta con los datos ingresados. ¿Querés continuar?')
    },

    validarObligatorios() {
      this.errores = {
        afiliadoId: this.form.afiliadoId ? '' : 'Seleccioná el afiliado de la consulta.',
        profesionalId: this.form.profesionalId ? '' : 'Seleccioná el profesional de la consulta.',
        fechaHora: this.form.fechaHora ? '' : 'Seleccioná la fecha y hora de la consulta.'
      }
      return Object.values(this.errores).some(Boolean)
    },
    limpiarError(campo) {
      if (String(this.form[campo]).trim()) this.errores[campo] = ''
    },
    async confirmarCreacion() {
      if (this.validarObligatorios()) return

      try {
        await consultasApi.create({
          afiliadoId: Number(this.form.afiliadoId),
          profesionalId: Number(this.form.profesionalId),
          modalidad: this.form.modalidad,
          fechaHora: this.form.fechaHora,
          motivo: this.form.motivo
        })
        this.irAConsultasAlCerrar = true
        this.mostrarFeedback('success', 'Consulta creada', 'La solicitud se registró correctamente.')
      } catch (error) {
        this.mostrarFeedback('error', 'No se pudo crear la consulta', this.mensajeError(error))
      }
    },
    cerrarFeedback() {
      this.feedback.visible = false
      if (this.irAConsultasAlCerrar) this.$router.push('/consultas')
    },
    mensajeError(error) {
      const respuesta = error.response?.data
      return respuesta?.mensaje || respuesta?.message || 'Ocurrió un error inesperado. Intentá nuevamente.'
    },
    mostrarFeedback(type, title, message) {
      this.feedback = { visible: true, type, title, message }
    }
  }
}
</script>

<style scoped>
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
