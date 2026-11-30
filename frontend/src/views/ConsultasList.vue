<template>
  <div>
    <FeedbackDialog
      :visible="feedback.visible"
      :type="feedback.type"
      :title="feedback.title"
      :message="feedback.message"
      @confirm="confirmarCancelacion"
      @close="feedback.visible = false"
    />
    <h2>Consultas</h2>
    <table v-if="consultas.length">
      <thead>
        <tr>
          <th>#</th>
          <th>Afiliado</th>
          <th>Profesional</th>
          <th>Especialidad</th>
          <th>Fecha y hora</th>
          <th>Modalidad</th>
          <th>Estado</th>
          <th>Motivo</th>
          <th>Acciones</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="consulta in consultas" :key="consulta.id">
          <td>{{ consulta.id }}</td>
          <td>{{ consulta.afiliado?.nombreCompleto }}</td>
          <td>{{ consulta.profesional?.nombreCompleto }}</td>
          <td>{{ consulta.profesional?.especialidad }}</td>
          <td>{{ formatFecha(consulta.fechaHora) }}</td>
          <td>{{ consulta.modalidad }}</td>
          <td>
            <span :class="['badge', `badge-${consulta.estado?.toLowerCase()}`]">{{ consulta.estado }}</span>
          </td>
          <td>{{ consulta.motivo }}</td>
          <td>
            <div class="acciones">
              <router-link class="btn-ver" :to="`/consultas/${consulta.id}`">Ver</router-link>
              <button class="btn-danger" @click="solicitarCancelacion(consulta)">Cancelar</button>
            </div>
          </td>
        </tr>
      </tbody>
    </table>
    <p v-else>No hay consultas registradas.</p>
  </div>
</template>

<script>
import { consultasApi } from '../services/api'
import FeedbackDialog from '../components/FeedbackDialog.vue'

export default {
  name: 'ConsultasList',
  components: { FeedbackDialog },
  data() {
    return {
      consultas: [],
      consultaPendiente: null,
      feedback: { visible: false, type: 'info', title: '', message: '' }
    }
  },
  async mounted() {
    await this.cargarConsultas()
  },
  methods: {
    async cargarConsultas() {
      try {
        const res = await consultasApi.getAll()
        this.consultas = res.data
      } catch (error) {
        this.mostrarFeedback('error', 'No se pudieron cargar las consultas', this.mensajeError(error))
      }
    },
    formatFecha(fecha) {
      return new Date(fecha).toLocaleString('es-AR')
    },
    solicitarCancelacion(consulta) {
      this.consultaPendiente = consulta
      this.mostrarFeedback(
        'confirm',
        '¿Cancelar consulta?',
        `Se cancelará la consulta #${consulta.id}. ¿Querés continuar?`
      )
    },
    async confirmarCancelacion() {
      try {
        await consultasApi.cancelar(this.consultaPendiente.id)
        this.consultaPendiente = null
        this.mostrarFeedback('success', 'Consulta cancelada', 'La consulta se canceló correctamente.')
        await this.cargarConsultas()
      } catch (error) {
        this.mostrarFeedback('error', 'No se pudo cancelar', this.mensajeError(error))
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
.badge {
  padding: 3px 10px;
  border-radius: 12px;
  font-size: 12px;
  font-weight: 600;
}
.badge-pendiente    { background: #fff3cd; color: #856404; }
.badge-confirmado   { background: #d4edda; color: #155724; }
.badge-cancelado    { background: #f8d7da; color: #721c24; }
.badge-atendido     { background: #d1ecf1; color: #0c5460; }
.badge-inasistencia { background: #e2e3e5; color: #383d41; }
.acciones {
  display: flex;
  align-items: center;
  gap: 8px;
}
.btn-ver {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  min-width: 58px;
  height: 32px;
  box-sizing: border-box;
  padding: 6px 14px;
  border: 1px solid #1a73e8;
  border-radius: 4px;
  background: #1a73e8;
  color: #fff;
  font-size: 13px;
  font-weight: 600;
  text-decoration: none;
  transition: background 0.2s, border-color 0.2s, transform 0.1s;
}
.btn-ver:hover {
  background: #1558b0;
  border-color: #1558b0;
}
.btn-ver:active {
  transform: translateY(1px);
}
.btn-danger {
  background-color: #dc3545;
  color: white;
  border: none;
  padding: 6px 12px;
  border-radius: 4px;
  cursor: pointer;
}
</style>
