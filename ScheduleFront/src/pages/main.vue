<template>
  <v-container fluid class="fill-height pa-3">
    <v-row no-gutters class="fill-height pa-5 align-start">
      <v-col cols="12" class="d-flex justify-space-between align-center mb-4">
        <div class="text-h5">
          Bem-vindo(a), {{ appStore.name }} !
        </div>

        <v-btn color="#2E7D32" elevation="2" icon @click="newTask()">
          <v-icon>mdi-plus</v-icon>
          <v-tooltip activator="parent" location="bottom">
            Adicionar nova tarefa
          </v-tooltip>
        </v-btn>
      </v-col>

      <v-col cols="12">
        <v-progress-linear v-if="loading" indeterminate color="primary" class="mb-4"></v-progress-linear>
        <tableTasks v-else :items="desserts" @refresh="fetchTasks" @editTask="editTask" @checkTask="checkTask" @deleteTask="deleteTask" />
      </v-col>
    </v-row>

    <Modal v-model="openModal" title="Nova Tarefa" @save="saveTask">
      <v-form>
        <v-text-field v-model="taskForm.title" label="Descrição da Tarefa" placeholder="Ex: Revisar relatório"
          variant="outlined" class="mb-2"></v-text-field>

      </v-form>
    </Modal>
    
    <Modal v-model="openDeleteModal" title="O item será excluído." @save="comfirmDeleteTask" confirmButton="Sim">
      <span>Tem certeza que deseja excluir a tarefa "{{ taskForm.title }}"?</span>
    </Modal>
  </v-container>
</template>

<script lang="ts" setup>
import { useAppStore } from "../stores/app";
import { ref, onMounted } from "vue";
import api from "../service/api";

const appStore = useAppStore();
const desserts = ref([]);
const loading = ref(true);
const openModal = ref(false);
const openDeleteModal = ref(false);

const taskForm = ref({
  id: null as number | null,
  idUser: null as number | null,
  title: '',
  dateCreate: null as string | null,
  dateCheck: null as string | null
});

const checkTask = async (item: any) => {
  try {
    const idTask = await item.id;

    await api.put(`/task/check/${idTask}`);

    fetchTasks();
  } catch (error) {
    console.error("Erro ao concluir tarefa:", error);
  }
};

const editTask = async (item: any) => {
  taskForm.value = {
    id: item.id,
    idUser: appStore.id,
    title: item.title,
    dateCreate: new Date(item.dateCreate).toISOString().substring(0, 16),
    dateCheck: item.dateCheck ? new Date(item.dateCheck).toISOString().substring(0, 16) : null
  };

  openModal.value = true;
};

const deleteTask = async (item: any) => {
  taskForm.value = {
    id: item.id,
    idUser: appStore.id,
    title: item.title,
    dateCreate: null,
    dateCheck: null
  };

  openDeleteModal.value = true;
};

const comfirmDeleteTask = async () => {
  try {
    if (!taskForm.value.id) return;

    await api.delete(`/task/${taskForm.value.id}`);
    openDeleteModal.value = false;
    fetchTasks();
    return;

  } catch (error) {
    console.error("Erro ao deletar tarefa:", error);
  }
};

const fetchTasks = async () => {
  try {
    loading.value = true;
    const response = await api.get(`/task/user/${appStore.id}`);

    desserts.value = response.data;
  } catch (error) {
    console.error("Erro ao buscar tarefas:", error);
  } finally {
    loading.value = false;
  }
};

const newTask = () => {
  taskForm.value = {
    id: null,
    idUser: appStore.id,
    title: '',
    dateCreate: new Date(Date.now()).toISOString().substring(0, 16),
    dateCheck: null
  };
  openModal.value = true;
};

const saveTask = async () => {
  if (!taskForm.value.title) return;

  try {
    if (taskForm.value.id) {
      const payload = {
        title: taskForm.value.title,
        dateCreate: taskForm.value.dateCreate ? new Date(taskForm.value.dateCreate).getTime() : null,
        dateCheck: taskForm.value.dateCheck ? new Date(taskForm.value.dateCheck).getTime() : null,
        idUser: taskForm.value.idUser
      };

      await api.put(`/task/${taskForm.value.id}`, payload);
      openModal.value = false;
      fetchTasks();
      return;
    }

    const payload = {
      title: taskForm.value.title,
      idUser: taskForm.value.idUser,
      dateCreate: Date.now(),
      dateCheck: taskForm.value.dateCheck ? new Date(taskForm.value.dateCheck).getTime() : null
    };
    console.log(payload)
    await api.post('/task', payload);
    openModal.value = false;
    fetchTasks();
    return;

  } catch (error) {
    console.error("Erro ao salvar tarefa:", error);
  }
};

onMounted(() => {
  fetchTasks();
});
</script>
