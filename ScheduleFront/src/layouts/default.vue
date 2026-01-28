<template>
  <v-app>
    <tool-bar v-if="appStore.isLoggedIn" />
    <v-main style="height: 100vh; overflow: hidden">
      <router-view />
    </v-main>
  </v-app>
</template>

<script lang="ts" setup>
import { useAppStore } from '../stores/app'
const appStore = useAppStore()
</script>
