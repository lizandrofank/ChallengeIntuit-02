<template>
  <div class="card" style="max-width: 560px">
    <FeedbackDialog
      :visible="feedback.visible"
      :type="feedback.type"
      :title="feedback.title"
      :message="feedback.message"
      :confirm-label="feedback.confirmLabel"
      :cancel-label="feedback.cancelLabel"
      @confirm="confirmarAlta"
      @close="cerrarFeedback"
    />

    <h2>Nuevo afiliado</h2>
    <form novalidate @submit.prevent="solicitarAlta">
      <div class="form-group">
        <label for="nombreCompleto">Nombre completo</label>
        <input id="nombreCompleto" v-model="form.nombreCompleto" type="text" placeholder="Juan Pérez" required :aria-invalid="Boolean(errores.nombreCompleto)" aria-describedby="nombreCompleto-error" @input="limpiarError('nombreCompleto')" />
        <small v-if="errores.nombreCompleto" id="nombreCompleto-error" class="field-error" role="alert">{{ errores.nombreCompleto }}</small>
      </div>

      <div class="form-group">
        <label for="dni">DNI</label>
        <input id="dni" v-model="form.dni" type="text" inputmode="numeric" placeholder="30123456" required :aria-invalid="Boolean(errores.dni)" aria-describedby="dni-error" @input="limpiarError('dni')" />
        <small v-if="errores.dni" id="dni-error" class="field-error" role="alert">{{ errores.dni }}</small>
      </div>

      <div class="form-group">
        <label for="email">Email</label>
        <input id="email" v-model="form.email" type="email" placeholder="juan.perez@email.com" required :aria-invalid="Boolean(errores.email)" aria-describedby="email-error" @input="limpiarError('email')" />
        <small v-if="errores.email" id="email-error" class="field-error" role="alert">{{ errores.email }}</small>
      </div>

      <div class="form-group">
        <label for="telefono">Teléfono</label>
        <input id="telefono" v-model="form.telefono" type="tel" placeholder="1123456789" required :aria-invalid="Boolean(errores.telefono)" aria-describedby="telefono-error" @input="limpiarError('telefono')" />
        <small v-if="errores.telefono" id="telefono-error" class="field-error" role="alert">{{ errores.telefono }}</small>
      </div>

      <div class="form-group">
        <label for="plan">Plan</label>
        <input id="plan" v-model="form.plan" type="text" placeholder="Plan Integral" required :aria-invalid="Boolean(errores.plan)" aria-describedby="plan-error" @input="limpiarError('plan')" />
        <small v-if="errores.plan" id="plan-error" class="field-error" role="alert">{{ errores.plan }}</small>
      </div>

      <div class="form-actions">
        <router-link class="button-secondary" to="/afiliados">Cancelar</router-link>
        <button type="submit">Confirmar afiliado</button>
      </div>
    </form>
  </div>
</template>

<script>
import { afiliadosApi } from '../services/api'
import FeedbackDialog from '../components/FeedbackDialog.vue'

export default {
  name: 'AfiliadoNuevo',
  components: { FeedbackDialog },
  data() {
    return {
      form: {
        nombreCompleto: '',
        dni: '',
        email: '',
        telefono: '',
        plan: ''
      },
      errores: { nombreCompleto: '', dni: '', email: '', telefono: '', plan: '' },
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
  methods: {
    solicitarAlta() {
      if (this.validarObligatorios()) return

      this.irAAfiliadosAlCerrar = false
      this.mostrarFeedback(
        'confirm',
        '¿Confirmar alta?',
        `Se dará de alta a ${this.form.nombreCompleto.trim()}. ¿Querés continuar?`
      )
    },
    validarObligatorios() {
      const email = this.form.email.trim()
      this.errores = {
        nombreCompleto: this.form.nombreCompleto.trim() ? '' : 'Ingresá el nombre completo del afiliado.',
        dni: this.form.dni.trim() ? '' : 'Ingresá el DNI del afiliado.',
        email: !email ? 'Ingresá el email del afiliado.' : (/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email) ? '' : 'Ingresá un email válido.'),
        telefono: this.form.telefono.trim() ? '' : 'Ingresá el teléfono del afiliado.',
        plan: this.form.plan.trim() ? '' : 'Ingresá el plan del afiliado.'
      }
      return Object.values(this.errores).some(Boolean)
    },
    limpiarError(campo) {
      const valor = this.form[campo].trim()
      if (!valor) return
      if (campo === 'email' && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(valor)) return
      this.errores[campo] = ''
    },
    async confirmarAlta() {
      if (this.validarObligatorios()) return

      try {
        await afiliadosApi.create({
          nombreCompleto: this.form.nombreCompleto.trim(),
          dni: this.form.dni.trim(),
          email: this.form.email.trim(),
          telefono: this.form.telefono.trim(),
          plan: this.form.plan.trim()
        })
        this.irAAfiliadosAlCerrar = true
        this.mostrarFeedback('success', 'Afiliado creado', 'El afiliado se registró correctamente.')
      } catch (error) {
        this.mostrarFeedback('error', 'No se pudo crear el afiliado', this.mensajeError(error))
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
