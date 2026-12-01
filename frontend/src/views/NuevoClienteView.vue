<script setup>
import { reactive, ref } from 'vue'
import { clientesApi } from '../Services/api.js'

const form = reactive({
  nombre: '',
  email: ''
})

const mensaje = ref('')
const tipoMensaje = ref('')

function mostrarMensaje(texto, tipo) {
  mensaje.value = texto
  tipoMensaje.value = tipo
}

async function guardarCliente() {
  if (!form.nombre.trim()) {
    mostrarMensaje('El nombre es obligatorio.', 'error')
    return
  }

  if (!form.email.includes('@') || !form.email.includes('.')) {
    mostrarMensaje('Ingresa un email valido.', 'error')
    return
  }

  try {
    await clientesApi.create({
      nombre: form.nombre,
      email: form.email
    })
    mostrarMensaje('Cliente registrado correctamente.', 'exito')
    form.nombre = ''
    form.email = ''
  } catch (error) {
    mostrarMensaje(error.response?.data?.message || 'Error al registrar el cliente.', 'error')
    console.error(error)
  }
}
</script>

<template>
  <div class="page-centrada">
    <div class="card">
      <div class="card-header">
        <div>
          <h2>Nuevo Cliente</h2>
          <p class="card-desc">Registra un cliente para asignarle compras y ventas</p>
        </div>
      </div>

      <form @submit.prevent="guardarCliente" class="form">
        <div class="field">
          <label>Nombre y apellido</label>
          <input v-model="form.nombre" type="text" placeholder="ej: Pedro Gonzales" />
        </div>

        <div class="field">
          <label>Email</label>
          <input v-model="form.email" type="text" placeholder="ej: pedro@mail.com" />
        </div>

        <p v-if="mensaje" :class="['mensaje', tipoMensaje]">{{ mensaje }}</p>

        <div class="acciones">
          <button type="submit" class="btn-primario">Guardar Cliente</button>
        </div>
      </form>
    </div>
  </div>
</template>
