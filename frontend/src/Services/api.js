import axios from 'axios'

const apiClient = axios.create({
  baseURL: 'https://localhost:7212',
  headers: {
    'Content-Type': 'application/json'
  }
})

export const clientesApi = {
  getAll() {
    return apiClient.get('/clientes')
  },

  create(data) {
    return apiClient.post('/clientes', data)
  }
}

export const transaccionesApi = {
  getAll(clienteId) {
    return apiClient.get('/transacciones', { params: { clienteId } })
  },

  create(data) {
    return apiClient.post('/transacciones', data)
  },

  delete(id) {
    return apiClient.delete(`/transacciones/${id}`)
  },

  getById(id) {
    return apiClient.get(`/transacciones/${id}`)
  },

  update(id, data) {
    return apiClient.patch(`/transacciones/${id}`, data)
  }
}

export const carteraApi = {
  obtener(clienteId) {
    return apiClient.get('/cartera', { params: { clienteId } })
  }
}
