import { createRouter, createWebHashHistory } from 'vue-router'
import ConsultasList from '../views/ConsultasList.vue'
import ConsultaNueva from '../views/ConsultaNueva.vue'
import ConsultaDetalle from '../views/ConsultaDetalle.vue'
import AfiliadosList from '../views/AfiliadosList.vue'
import AfiliadoNuevo from '../views/AfiliadoNuevo.vue'
import AfiliadoEditar from '../views/AfiliadoEditar.vue'

const routes = [
  { path: '/',                  redirect: '/consultas'      },
  { path: '/consultas',         component: ConsultasList    },
  { path: '/consultas/nuevo',   component: ConsultaNueva    },
  { path: '/consultas/:id',     component: ConsultaDetalle  },
  { path: '/afiliados',         component: AfiliadosList    },
  { path: '/afiliados/nuevo',   component: AfiliadoNuevo    },
  { path: '/afiliados/:id/editar', component: AfiliadoEditar }
]

const router = createRouter({
  history: createWebHashHistory(),
  routes
})

export default router
