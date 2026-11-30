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
      <h2>Sedes</h2>
      <router-link class="button-primary" to="/sedes/nuevo">Nueva Sede</router-link>
    </div>

    <p v-if="cargando">Cargando sedes...</p>
    <p v-else-if="errorCarga" class="error-message">{{ errorCarga }}</p>
    <table v-else-if="sedes.length">
      <thead>
        <tr>
          <th>#</th>
          <th>Nombre</th>
          <th>Dirección</th>
          <th>Acciones</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="sede in sedes" :key="sede.id">
          <td>{{ sede.id }}</td>
          <td>{{ sede.nombre }}</td>
          <td>{{ sede.direccion }}</td>
          <td>
            <div class="acciones">
              <router-link class="button-edit" :to="`/sedes/${sede.id}/editar`">Editar</router-link>
              <button class="btn-danger" @click="solicitarEliminacion(sede)">Eliminar</button>
            </div>
          </td>
        </tr>
      </tbody>
    </table>
    <p v-else>No hay sedes registradas.</p>
  </div>
</template>

<script>
import { sedesApi } from '../services/api'
import FeedbackDialog from '../components/FeedbackDialog.vue'

export default {
  name: 'SedesList',
  components: { FeedbackDialog },
  data() {
    return {
      sedes: [],
      cargando: true,
      errorCarga: '',
      sedePendiente: null,
      feedback: { visible: false, type: 'info', title: '', message: '' }
    }
  },
  async mounted() {
    try {
      const res = await sedesApi.getAll()
      this.sedes = res.data
    } catch (error) {
      this.errorCarga = this.mensajeError(error, 'No se pudieron cargar las sedes.')
    } finally {
      this.cargando = false
    }
  },
  methods: {
    solicitarEliminacion(sede) {
      this.sedePendiente = sede
      this.mostrarFeedback(
        'confirm',
        '¿Eliminar sede?',
        `Se eliminará ${sede.nombre}. Esta acción no se puede deshacer.`
      )
    },
    async confirmarEliminacion() {
      if (!this.sedePendiente) return

      try {
        await sedesApi.delete(this.sedePendiente.id)
        this.sedes = this.sedes.filter(sede => sede.id !== this.sedePendiente.id)
        this.sedePendiente = null
        this.mostrarFeedback('success', 'Sede eliminada', 'La sede se eliminó correctamente.')
      } catch (error) {
        this.mostrarFeedback('error', 'No se pudo eliminar la sede', this.mensajeError(error))
      }
    },
    mensajeError(error, fallback = 'Ocurrió un error inesperado. Intentá nuevamente.') {
      const respuesta = error.response?.data
      return respuesta?.mensaje || respuesta?.message || error.message || fallback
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
