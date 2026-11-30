<template>
  <div>
    <FeedbackDialog
      :visible="feedback.visible"
      :type="feedback.type"
      :title="feedback.title"
      :message="feedback.message"
      @confirm="confirmarAccion"
      @close="feedback.visible = false"
    />
    <router-link to="/consultas" style="font-size:14px; color:#1a73e8">← Volver a consultas</router-link>
    <div v-if="consulta" class="card" style="margin-top: 20px; max-width: 560px">
      <h2>Consulta #{{ consulta.id }}</h2>
      <div class="detail-row"><span class="label">Afiliado</span><span>{{ consulta.afiliado?.nombreCompleto }}</span></div>
      <div class="detail-row"><span class="label">DNI</span><span>{{ consulta.afiliado?.dni }}</span></div>
      <div class="detail-row"><span class="label">Profesional</span><span>{{ consulta.profesional?.nombreCompleto }}</span></div>
      <div class="detail-row"><span class="label">Especialidad</span><span>{{ consulta.profesional?.especialidad }}</span></div>
      <div class="detail-row"><span class="label">Fecha y hora</span><span>{{ formatFecha(consulta.fechaHora) }}</span></div>
      <div class="detail-row"><span class="label">Modalidad</span><span>{{ consulta.modalidad }}</span></div>
      <div class="detail-row"><span class="label">Estado</span><span>{{ consulta.estado }}</span></div>
      <div class="detail-row"><span class="label">Motivo</span><span>{{ consulta.motivo }}</span></div>

      <div style="margin-top: 24px">
        <div class="form-group">
          <label>Cambiar estado</label>
          <select v-model="nuevoEstado">
            <option v-for="e in estados" :key="e" :value="e">{{ e }}</option>
          </select>
        </div>
        <button @click="solicitarAccion('estado')" style="margin-bottom: 16px">Actualizar estado</button>
      </div>

      <div style="display: flex; gap: 10px">
        <button @click="solicitarAccion('atencion')">Registrar atención</button>
        <button class="btn-danger" @click="solicitarAccion('cancelar')">Cancelar consulta</button>
        <button @click="solicitarAccion('inasistencia')">Marcar inasistencia</button>
      </div>
    </div>
    <p v-else-if="cargando">Cargando consulta...</p>
    <p v-else>No se pudo mostrar la consulta.</p>
  </div>
</template>

<script>
import { consultasApi } from '../services/api'
import FeedbackDialog from '../components/FeedbackDialog.vue'

export default {
  name: 'ConsultaDetalle',
  components: { FeedbackDialog },
  data() {
    return {
      consulta: null,
      cargando: true,
      nuevoEstado: 'Pendiente',
      estados: ['Pendiente', 'Confirmado', 'Cancelado', 'Atendido', 'Inasistencia'],
      accionPendiente: null,
      feedback: { visible: false, type: 'info', title: '', message: '' }
    }
  },
  async mounted() {
    try {
      const res = await consultasApi.getById(this.$route.params.id)
      this.consulta = res.data
      this.nuevoEstado = this.consulta.estado
      this.cargando = false
    } catch (error) {
      this.cargando = false
      this.mostrarFeedback('error', 'No se pudo cargar la consulta', this.mensajeError(error))
    }
  },
  methods: {
    formatFecha(fecha) {
      return new Date(fecha).toLocaleString('es-AR')
    },
    solicitarAccion(accion) {
      this.accionPendiente = accion
      const mensajes = {
        estado: ['¿Actualizar estado?', `El estado cambiará a «${this.nuevoEstado}». ¿Querés continuar?`],
        atencion: ['¿Registrar atención?', 'Se registrará la atención de esta consulta. ¿Querés continuar?'],
        cancelar: ['¿Cancelar consulta?', 'Esta acción cambiará el estado de la consulta. ¿Querés continuar?'],
        inasistencia: ['¿Marcar inasistencia?', 'La consulta quedará registrada como inasistencia. ¿Querés continuar?']
      }
      this.mostrarFeedback('confirm', mensajes[accion][0], mensajes[accion][1])
    },
    async confirmarAccion() {
      try {
        let respuesta
        if (this.accionPendiente === 'estado') {
          respuesta = await consultasApi.actualizarEstado(this.consulta.id, { estado: this.nuevoEstado })
        } else if (this.accionPendiente === 'atencion') {
          respuesta = await consultasApi.registrarAtencion(this.consulta.id)
        } else if (this.accionPendiente === 'cancelar') {
          respuesta = await consultasApi.cancelar(this.consulta.id)
        } else if (this.accionPendiente === 'inasistencia') {
          respuesta = await consultasApi.marcarInasistencia(this.consulta.id)
        }

        if (respuesta?.data && typeof respuesta.data === 'object') {
          this.consulta = respuesta.data
        } else {
          const actualizada = await consultasApi.getById(this.consulta.id)
          this.consulta = actualizada.data
        }
        this.nuevoEstado = this.consulta.estado
        const accion = this.accionPendiente
        this.accionPendiente = null
        const exitos = {
          estado: 'El estado de la consulta se actualizó correctamente.',
          atencion: 'La atención se registró correctamente.',
          cancelar: 'La consulta se canceló correctamente.',
          inasistencia: 'La inasistencia se registró correctamente.'
        }
        this.mostrarFeedback('success', 'Acción completada', exitos[accion])
      } catch (error) {
        this.mostrarFeedback('error', 'No se pudo completar la acción', this.mensajeError(error))
      }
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
.detail-row {
  display: flex;
  padding: 10px 0;
  border-bottom: 1px solid #f0f0f0;
  font-size: 14px;
}
.label {
  width: 130px;
  font-weight: 600;
  color: #666;
  flex-shrink: 0;
}
</style>
