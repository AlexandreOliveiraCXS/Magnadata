<template>
    <v-dialog v-model="model" persistent max-width="500">
        <v-card class="rounded-lg ">
            <v-card-title class="text-h5 text-white pa-4 d-flex justify-space-between align-center">
                {{ title }}

                <v-btn class="icon-cancel" @click="model = false" icon>
                    <v-icon icon="mdi-close"></v-icon>
                    <v-tooltip activator="parent" location="bottom">
                        Fechar tela
                    </v-tooltip>
                </v-btn>
            </v-card-title>
            <v-card-text class="pa-4">
                <slot></slot>
            </v-card-text>

            <v-divider></v-divider>

            <v-card-actions class="pa-4">
                <v-spacer></v-spacer>
                <v-btn class="icon-cancel" variant="elevated" @click="model = false">
                    Cancelar
                </v-btn>
                <v-btn class="icon-save" variant="elevated" @click="$emit('save')">
                    {{confirmButton }}
                </v-btn>
            </v-card-actions>
        </v-card>
    </v-dialog>
</template>

<script setup>
const model = defineModel()

defineProps({
    title: {
        type: String,
        default: 'Nova Tarefa'
    },
    confirmButton: {
        type: String,
        default: 'Salvar'
    }
})

</script>

<style scoped>
.icon-save:hover {
    color: #2E7D32;
}

.icon-cancel:hover {
    color: #f43f5e;
}
</style>
