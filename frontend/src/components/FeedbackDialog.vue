<template>
  <div v-if="visible" class="dialog-backdrop" tabindex="-1" autofocus @keydown.esc="close">
    <section class="dialog-card" :class="`dialog-${type}`" role="dialog" aria-modal="true" aria-labelledby="feedback-title">
      <div class="dialog-icon" aria-hidden="true">{{ icon }}</div>
      <h2 id="feedback-title">{{ title }}</h2>
      <p>{{ message }}</p>
      <div class="dialog-actions">
        <template v-if="type === 'confirm'">
          <button type="button" class="button-secondary" @click="$emit('close')">{{ cancelLabel }}</button>
          <button type="button" class="button-primary" @click="$emit('confirm')">{{ confirmLabel }}</button>
        </template>
        <button v-else type="button" class="button-primary" @click="$emit('close')">OK</button>
      </div>
    </section>
  </div>
</template>

<script>
export default {
  name: 'FeedbackDialog',
  props: {
    visible: { type: Boolean, default: false },
    type: { type: String, default: 'info' },
    title: { type: String, default: 'Aviso' },
    message: { type: String, default: '' },
    confirmLabel: { type: String, default: 'Sí, continuar' },
    cancelLabel: { type: String, default: 'No, volver' }
  },
  emits: ['confirm', 'close'],
  computed: {
    icon() {
      return { confirm: '?', success: '✓', error: '!', warning: '!', info: 'i' }[this.type] || 'i'
    }
  },
  methods: {
    close(event) {
      if (event.key === 'Escape') this.$emit('close')
    }
  }
}
</script>

<style scoped>
.dialog-backdrop {
  position: fixed;
  inset: 0;
  z-index: 1000;
  display: grid;
  place-items: center;
  padding: 20px;
  background: rgba(15, 23, 42, 0.52);
  backdrop-filter: blur(3px);
}
.dialog-card {
  width: min(100%, 420px);
  padding: 28px;
  border: 1px solid #e8edf4;
  border-radius: 16px;
  background: #fff;
  box-shadow: 0 24px 70px rgba(15, 23, 42, 0.24);
  text-align: center;
  animation: dialog-enter 160ms ease-out;
}
.dialog-icon {
  display: grid;
  width: 48px;
  height: 48px;
  margin: 0 auto 14px;
  place-items: center;
  border-radius: 50%;
  background: #eaf2ff;
  color: #1a73e8;
  font-size: 24px;
  font-weight: 700;
}
.dialog-success .dialog-icon { background: #e8f7ee; color: #20834b; }
.dialog-error .dialog-icon,
.dialog-warning .dialog-icon,
.dialog-confirm .dialog-icon { background: #fff2e8; color: #c45117; }
.dialog-card h2 { margin: 0 0 8px; color: #172033; font-size: 20px; }
.dialog-card p { margin: 0; color: #5b6575; font-size: 14px; line-height: 1.6; white-space: pre-line; }
.dialog-actions { display: flex; justify-content: center; gap: 10px; margin-top: 24px; }
.dialog-actions button {
  min-height: 40px;
  padding: 9px 16px;
  border: 0;
  border-radius: 8px;
  font-size: 14px;
  font-weight: 600;
  cursor: pointer;
  transition: background 150ms ease, transform 150ms ease;
}
.dialog-actions button:hover { transform: translateY(-1px); }
.button-primary { background: #1a73e8; color: #fff; }
.button-primary:hover { background: #1558b0; }
.button-secondary { background: #eef1f5; color: #394456; }
.button-secondary:hover { background: #e1e6ed; }
.dialog-error .button-primary { background: #c83d4b; }
.dialog-error .button-primary:hover { background: #a92c39; }
@keyframes dialog-enter {
  from { opacity: 0; transform: translateY(8px) scale(0.98); }
  to { opacity: 1; transform: translateY(0) scale(1); }
}
@media (prefers-reduced-motion: reduce) {
  .dialog-card { animation: none; }
  .dialog-actions button { transition: none; }
}
</style>
