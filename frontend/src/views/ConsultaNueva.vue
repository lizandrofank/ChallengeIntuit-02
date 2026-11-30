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
    <form @submit.prevent="guardar">
      <div class="form-group">
        <label>Afiliado</label>
        <select v-model="form.afiliadoId">
          <option value="">Seleccioná un afiliado</option>
          <option v-for="a in afiliados" :key="a.id" :value="a.id">
            {{ a.nombreCompleto }} — DNI {{ a.dni }}
          </option>
        </select>
      </div>
      <div class="form-group">
        <label>Profesional</label>
        <select v-model="form.profesionalId">
          <option value="">Seleccioná un profesional</option>
          <option v-for="p in profesionales" :key="p.id" :value="p.id">
            {{ p.nombreCompleto }} — {{ p.especialidad }}
          </option>
        </select>
      </div>
      <div class="form-group">
        <label>Modalidad</label>
        <select v-model="form.modalidad">
          <option value="Presencial">Presencial</option>
          <option value="Virtual">Virtual</option>
        </select>
      </div>
      <div class="form-group">
        <label>Fecha y hora</label>
        <input type="datetime-local" v-model="form.fechaHora" required />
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
      if (!this.form.fechaHora) {
        this.mostrarFeedback('warning', 'Falta la fecha y hora', 'Seleccioná cuándo querés agendar la consulta.')
        return
      }

      this.irAConsultasAlCerrar = false
      this.mostrarFeedback('confirm', '¿Confirmar consulta?', 'Se enviará la solicitud de consulta con los datos ingresados. ¿Querés continuar?')
    },

    async confirmarCreacion() {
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
