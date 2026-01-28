<template>
  <v-container class="fill-height" fluid>
    <v-row align="center" justify="center">
      <v-col cols="12" sm="8" md="4">
        <v-card class="elevation-12 pa-4">
          <v-card-title class="text-h5 text-center mb-4">
            Acesso ao Sistema
          </v-card-title>

          <v-card-text>
            <v-form @submit.prevent="handleLogin">
              <v-text-field v-model="name" label="Nome" prepend-inner-icon="mdi-account" type="text"
                variant="outlined"></v-text-field>

              <v-text-field v-model="email" label="E-mail" prepend-inner-icon="mdi-email" type="email"
                variant="outlined" required></v-text-field>

              <v-btn type="submit" color="primary" block size="large" class="mt-4" :loading="loading">
                Entrar
              </v-btn>
            </v-form>
          </v-card-text>
        </v-card>
      </v-col>
    </v-row>
  </v-container>
</template>

<script setup>
import { ref } from 'vue';
import { useAppStore } from '../stores/app';
import router from '@/router';
import api from "../service/api";


const appStore = useAppStore()
const email = ref('')
const name = ref('')
const loading = ref(false)

const handleLogin = async () => {
  loading.value = true

  const payload = {
    email: email.value,
    name: name.value,
  };

  try {
    const response = await api.post(`/user`, payload);

    appStore.setUserLoginState(response.data);
    loading.value = false
    router.push('main')
  } catch (error) {

  }

}
</script>

<style scoped></style>