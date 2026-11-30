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
      <h2>Afiliados</h2>
      <router-link class="button-primary" to="/afiliados/nuevo">Nuevo afiliado</router-link>
    </div>
    <table v-if="afiliados.length">
      <thead>
        <tr>
          <th>#</th>
          <th>Nombre</th>
          <th>DNI</th>
          <th>Email</th>
          <th>Teléfono</th>
          <th>Plan</th>
          <th>Consultas usadas</th>
          <th>Bloqueado</th>
          <th>Acciones</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="a in afiliados" :key="a.id">
          <td>{{ a.id }}</td>
          <td>{{ a.nombreCompleto }}</td>
          <td>{{ a.dni }}</td>
          <td>{{ a.email }}</td>
          <td>{{ a.telefono }}</td>
          <td>{{ a.plan }}</td>
          <td>{{ a.consultasUsadas }}</td>
          <td>
            <span v-if="a.bloqueado" style="color: #d32f2f; font-weight: 600">Sí</span>
            <span v-else style="color: #388e3c">No</span>
          </td>
          <td>
            <div class="acciones">
              <router-link class="button-edit" :to="`/afiliados/${a.id}/editar`">Editar</router-link>
              <button class="btn-danger" @click="solicitarEliminacion(a)">Eliminar</button>
            </div>
          </td>
        </tr>
      </tbody>
    </table>
    <p v-else>No hay afiliados registrados.</p>
  </div>
</template>

<script>
import { afiliadosApi } from '../services/api'
import FeedbackDialog from '../components/FeedbackDialog.vue'

export default {
  name: 'AfiliadosList',
  components: { FeedbackDialog },
  data() {
    return {
      afiliados: [],
      afiliadoPendiente: null,
      feedback: { visible: false, type: 'info', title: '', message: '' }
    }
  },
  async mounted() {
    try {
      const res = await afiliadosApi.getAll()
      this.afiliados = res.data
    } catch (error) {
      this.mostrarFeedback('error', 'No se pudieron cargar los afiliados', this.mensajeError(error))
    }
  },
  methods: {
    solicitarEliminacion(afiliado) {
      this.afiliadoPendiente = afiliado
      this.mostrarFeedback(
        'confirm',
        '¿Eliminar afiliado?',
        `Se eliminará a ${afiliado.nombreCompleto}. Esta acción no se puede deshacer.`
      )
    },
    async confirmarEliminacion() {
      try {
        await afiliadosApi.delete(this.afiliadoPendiente.id)
        this.afiliados = this.afiliados.filter(a => a.id !== this.afiliadoPendiente.id)
        this.afiliadoPendiente = null
        this.mostrarFeedback('success', 'Afiliado eliminado', 'El afiliado se eliminó correctamente.')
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
  justify-content: center;
  min-height: 32px;
  box-sizing: border-box;
  padding: 6px 12px;
  border-radius: 4px;
  background: #1a73e8;
  color: #fff;
  font-size: 13px;
  font-weight: 600;
  text-decoration: none;
}
.button-edit:hover {
  background: #1558b0;
}
</style>
