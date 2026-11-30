import { createRouter, createWebHashHistory } from 'vue-router'
import ConsultasList from '../views/ConsultasList.vue'
import ConsultaNueva from '../views/ConsultaNueva.vue'
import ConsultaDetalle from '../views/ConsultaDetalle.vue'
import AfiliadosList from '../views/AfiliadosList.vue'
import AfiliadoNuevo from '../views/AfiliadoNuevo.vue'
import AfiliadoEditar from '../views/AfiliadoEditar.vue'
import ProfesionalesList from '../views/ProfesionalesList.vue'
import ProfesionalNuevo from '../views/ProfesionalNuevo.vue'
import ProfesionalEditar from '../views/ProfesionalEditar.vue'
import SedesList from '../views/SedesList.vue'
import SedeForm from '../views/SedeForm.vue'

const routes = [
  { path: '/',                  redirect: '/consultas'      },
  { path: '/consultas',         component: ConsultasList    },
  { path: '/consultas/nuevo',   component: ConsultaNueva    },
  { path: '/consultas/:id',     component: ConsultaDetalle  },
  { path: '/afiliados',         component: AfiliadosList    },
  { path: '/afiliados/nuevo',   component: AfiliadoNuevo    },
  { path: '/afiliados/:id/editar', component: AfiliadoEditar },
  { path: '/profesionales',     component: ProfesionalesList },
  { path: '/profesionales/nuevo', component: ProfesionalNuevo },
  { path: '/profesionales/:id/editar', component: ProfesionalEditar },
  { path: '/sedes', component: SedesList },
  { path: '/sedes/nuevo', component: SedeForm },
  { path: '/sedes/:id/editar', component: SedeForm }
]

const router = createRouter({
  history: createWebHashHistory(),
  routes
})

export default router
