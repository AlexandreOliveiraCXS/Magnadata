<template>
  <v-table fixed-header height="calc(100vh - 220px)" class="rounded-lg border">
    <thead>
      <tr class="t-head">
        <th class="text-left">Tarefa</th>
        <th class="text-left">Data de Criação</th>
        <th class="text-left d-none d-sm-table-cell">Data de Realização</th>
        <th class="text-right">Ações</th>
      </tr>
    </thead>
    <tbody>
      <tr v-for="item in items" :key="item.title">
        <td>{{ item.title }}</td>
        <td>{{ formatDate(item.dateCreate) }}</td>
        <td class="d-none d-sm-table-cell">{{ formatDate(item.dateCheck) }}</td>
        <td>
          <div class="d-flex flex-row ga-1 justify-end">
            <v-btn class="icon-success" @click="checkTask(item)" icon>
              <v-icon>mdi mdi-book-check</v-icon>
              <v-tooltip activator="parent" location="bottom">
                Concluir tarefa
              </v-tooltip>
            </v-btn>

            <v-btn class="icon-edit" @click="editTask(item)" icon>
              <v-icon>mdi-clipboard-edit-outline</v-icon>
              <v-tooltip activator="parent" location="bottom">
                Editar nova tarefa
              </v-tooltip>
            </v-btn>

            <v-btn class="icon-delete" @click="deleteTask(item)" icon>
              <v-icon>mdi-delete-empty-outline</v-icon>
              <v-tooltip activator="parent" location="bottom">
                Excluir tarefa
              </v-tooltip>
            </v-btn>
          </div>
        </td>
      </tr>
    </tbody>
  </v-table>
</template>

<script setup>
import api from "../service/api";

const props = defineProps({
  items: {
    type: Array,
    default: () => []
  }
})

const emit = defineEmits(['refresh']);

const deleteTask = async (item) => {
  emit('deleteTask', item);
}

const checkTask = async (item) => {
  emit('checkTask', item);
}

const editTask = async (item) => {
  emit('editTask', item);
}

const formatDate = (date) => {
  if (!date) return '-'
  return new Date(date).toLocaleString("pt-BR", {
    day: "2-digit",
    month: "2-digit",
    year: "numeric",
    hour: "2-digit",
    minute: "2-digit",
  })
}
</script>

<style scoped>
.t-head th {
  background-color: #757575 !important;
  /* Usei um tom escuro condizente com seu tema */
  color: #212121 !important;
}

.icon-success:hover {
  color: #2E7D32;
}

.icon-edit:hover {
  color: #2196f3;
}

.icon-delete:hover {
  color: #f43f5e;
}
</style>