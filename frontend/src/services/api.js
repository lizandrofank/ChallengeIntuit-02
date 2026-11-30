import axios from 'axios'

const BASE_URL = 'http://localhost:5000'

export const consultasApi = {
  getAll:             ()          => axios.get(`${BASE_URL}/consultas`),
  getById:            (id)        => axios.get(`${BASE_URL}/consultas/${id}`),
  create:             (data)      => axios.post(`${BASE_URL}/consultas`, data),
  cancelar:           (id)        => axios.post(`${BASE_URL}/consultas/cancelar/${id}`),
  marcarInasistencia: (id)        => axios.post(`${BASE_URL}/consultas/${id}/inasistencia`),
  registrarAtencion:  (id)        => axios.post(`${BASE_URL}/consultas/${id}/atencion`),
  actualizarEstado:   (id, data)  => axios.put(`${BASE_URL}/consultas/${id}/estado`, data)
}

export const afiliadosApi = {
  getAll:  ()          => axios.get(`${BASE_URL}/afiliados`),
  getById: (id)        => axios.get(`${BASE_URL}/afiliados/${id}`),
  create:  (data)      => axios.post(`${BASE_URL}/afiliados`, data),
  update:  (id, data)  => axios.put(`${BASE_URL}/afiliados/${id}`, data),
  delete:  (id)        => axios.delete(`${BASE_URL}/afiliados/${id}`)
}

export const profesionalesApi = {
  getAll:  ()          => axios.get(`${BASE_URL}/Profesionales`),
  getById: (id)        => axios.get(`${BASE_URL}/Profesionales/${id}`),
  create:  (data)      => axios.post(`${BASE_URL}/Profesionales`, data),
  update:  (id, data)  => axios.put(`${BASE_URL}/Profesionales/${id}`, data),
  delete:  (id)        => axios.delete(`${BASE_URL}/Profesionales/${id}`)
}

export const sedesApi = {
  getAll:  ()          => axios.get(`${BASE_URL}/Sedes`),
  getById: (id)        => axios.get(`${BASE_URL}/Sedes/${id}`),
  create:  (data)      => axios.post(`${BASE_URL}/Sedes`, data),
  update:  (id, data)  => axios.put(`${BASE_URL}/Sedes/${id}`, data),
  delete:  (id)        => axios.delete(`${BASE_URL}/Sedes/${id}`)
}
