<template>
  <div>
    <FeedbackDialog
      :visible="feedback.visible"
      :type="feedback.type"
      :title="feedback.title"
      :message="feedback.message"
      @confirm="confirmarEliminacion"
      @close="feedback.visible = false"
    />
    <div class="list-header">
      <h2>Profesionales</h2>
      <router-link class="button-primary" to="/profesionales/nuevo">Nuevo profesional</router-link>
    </div>

    <p v-if="cargando">Cargando profesionales...</p>
    <p v-else-if="errorCarga" class="error-message">{{ errorCarga }}</p>
    <table v-else-if="profesionales.length">
      <thead>
        <tr>
          <th>#</th>
          <th>Nombre</th>
          <th>Especialidad</th>
          <th>Sede</th>
          <th>Acciones</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="profesional in profesionales" :key="profesional.id">
          <td>{{ profesional.id }}</td>
          <td>{{ profesional.nombreCompleto }}</td>
          <td>{{ profesional.especialidad }}</td>
          <td>{{ profesional.sede?.nombre || `Sede ${profesional.sedeId}` }}</td>
          <td>
            <div class="acciones">
              <router-link class="button-edit" :to="`/profesionales/${profesional.id}/editar`">Editar</router-link>
              <button class="btn-danger" @click="solicitarEliminacion(profesional)">Eliminar</button>
            </div>
          </td>
        </tr>
      </tbody>
    </table>
    <p v-else>No hay profesionales registrados.</p>
  </div>
</template>

<script>
import { profesionalesApi } from '../services/api'
import FeedbackDialog from '../components/FeedbackDialog.vue'

export default {
  name: 'ProfesionalesList',
  components: { FeedbackDialog },
  data() {
    return {
      profesionales: [],
      cargando: true,
      errorCarga: '',
      profesionalPendiente: null,
      feedback: { visible: false, type: 'info', title: '', message: '' }
    }
  },
  async mounted() {
    try {
      const res = await profesionalesApi.getAll()
      this.profesionales = res.data
    } catch (error) {
      const respuesta = error.response?.data
      this.errorCarga = respuesta?.mensaje || respuesta?.message || error.message || 'No se pudieron cargar los profesionales.'
    } finally {
      this.cargando = false
    }
  },
  methods: {
    solicitarEliminacion(profesional) {
      this.profesionalPendiente = profesional
      this.mostrarFeedback(
        'confirm',
        '¿Eliminar profesional?',
        `Se eliminará a ${profesional.nombreCompleto}. Esta acción no se puede deshacer.`
      )
    },
    async confirmarEliminacion() {
      if (!this.profesionalPendiente) return

      try {
        await profesionalesApi.delete(this.profesionalPendiente.id)
        this.profesionales = this.profesionales.filter(profesional => profesional.id !== this.profesionalPendiente.id)
        this.profesionalPendiente = null
        this.mostrarFeedback('success', 'Profesional eliminado', 'El profesional se eliminó correctamente.')
      } catch (error) {
        this.mostrarFeedback('error', 'No se pudo eliminar', this.mensajeError(error))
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
.list-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 20px;
}
.list-header h2 {
  margin: 0;
}
.button-primary {
  display: inline-flex;
  align-items: center;
  min-height: 36px;
  box-sizing: border-box;
  padding: 8px 14px;
  border-radius: 6px;
  background: #1a73e8;
  color: #fff;
  font-size: 13px;
  font-weight: 600;
  text-decoration: none;
}
.button-primary:hover {
  background: #1558b0;
}
.acciones {
  display: flex;
  align-items: center;
  gap: 8px;
}
.button-edit {
  display: inline-flex;
  align-items: center;
  min-height: 32px;
  box-sizing: border-box;
  padding: 6px 12px;
  border-radius: 4px;
  background: #eef1f5;
  color: #394456;
  font-size: 13px;
  text-decoration: none;
}
.button-edit:hover {
  background: #e1e6ed;
}
.error-message {
  color: #d32f2f;
}
</style>
