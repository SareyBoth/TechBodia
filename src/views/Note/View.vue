<template>
    <div class="flex h-screen bg-gray-50">
        <AppSideBar />

        <div class="flex-1 flex flex-col overflow-hidden">
            <HeaderBar />
            <main class="flex-1 overflow-x-hidden overflow-y-auto bg-gray-50">
                <div class="max-w-4xl mx-auto py-10 px-4 sm:px-6 lg:px-8">
                    <h1 class="text-3xl font-bold text-gray-900 mb-6">Note Detail</h1>

                    <div class="bg-white shadow rounded-lg p-6 space-y-6">
                        <div>
                            <h2
                                class="text-xl font-semibold text-indigo-700"
                                v-html="note.title"
                            ></h2>
                            <p class="mt-2 text-gray-600" v-html="note.content"></p>
                        </div>

                        <div class="text-sm text-gray-500">
                            <p><strong>Created:</strong> {{ formatDate(note.createdAt) }}</p>
                            <p><strong>Updated:</strong> {{ formatDate(note.updatedAt) }}</p>
                        </div>
                    </div>
                </div>
            </main>
        </div>
    </div>
</template>

<script lang="ts">
import { defineComponent, ref, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import HeaderBar from '../../components/HeaderBar.vue'
import AppSideBar from '../../components/SideBar.vue'

export default defineComponent({
    name: 'ViewNotePage',
    components: {
        HeaderBar,
        AppSideBar,
    },
    setup() {
        const route = useRoute()
        const noteId = route.params.id
        const note = ref({
            id: 0,
            userId: 0,
            title: '',
            content: '',
            createdAt: '',
            updatedAt: '',
            isArchived: false,
            isDeleted: false,
        })

        const formatDate = (dateStr: string) => {
            const date = new Date(dateStr)
            return date.toLocaleString()
        }

        onMounted(async () => {
            try {
                const response = await fetch(
                    `${import.meta.env.VITE_API_BASE_URL}notes/${noteId}`,
                    {
                        headers: {
                            Authorization: `Bearer ${localStorage.getItem('token')}`,
                        },
                    },
                )

                if (!response.ok) {
                    throw new Error('Failed to fetch note.')
                }

                note.value = await response.json()
            } catch (error) {
                console.error('Error loading note:', error)
                alert('Could not load note.')
            }
        })

        return {
            note,
            formatDate,
        }
    },
})
</script>
