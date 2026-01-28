<template>
  <v-app-bar height="80" elevation="2">
    <v-app-bar-title class="ml-5">Cadastro de Tarefas</v-app-bar-title>
    <template v-slot:append>
      <v-img src="/magna-data-logo-branco.png" width="90" height="60" class="mr-5"></v-img>
      <v-btn elevation="2" icon @click="logout" class="icon-logout">
        <v-icon>mdi-logout</v-icon>
        <v-tooltip activator="parent" location="bottom">
          Sair
        </v-tooltip>
      </v-btn>
    </template>
  </v-app-bar>
</template>

<script setup>
import { useAppStore } from "../stores/app";
import { useRouter } from "vue-router";

const appStore = useAppStore()
const router = useRouter()

const logout = () => {
  appStore.logout();
  router.push("/");
}

</script>

<style>
.icon-logout:hover {
  color: #f43f5e;
}
</style>