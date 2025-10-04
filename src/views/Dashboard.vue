<template>
    <div class="flex h-screen bg-gray-50">
        <AppSideBar />

        <div class="flex-1 flex flex-col overflow-hidden">
            <AppHeader />

            <main class="flex-1 overflow-x-hidden overflow-y-auto bg-gray-50">
                <div class="max-w-7xl mx-auto py-10 px-4 sm:px-6 lg:px-8">
                    <div class="flex justify-between items-center mb-8">
                        <h1 class="text-3xl font-bold leading-tight text-gray-900">Note</h1>
                        <button
                            @click="goToCreateNote"
                            class="inline-flex items-center px-4 py-2 bg-indigo-600 text-white text-sm font-medium rounded-md hover:bg-indigo-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-indigo-500"
                        >
                            <svg
                                xmlns="http://www.w3.org/2000/svg"
                                class="h-5 w-5 mr-2"
                                viewBox="0 0 20 20"
                                fill="currentColor"
                            >
                                <path
                                    fill-rule="evenodd"
                                    d="M10 5a1 1 0 011 1v3h3a1 1 0 110 2h-3v3a1 1 0 11-2 0v-3H6a1 1 0 110-2h3V6a1 1 0 011-1z"
                                    clip-rule="evenodd"
                                />
                            </svg>
                            Create Note
                        </button>
                    </div>

                    <div class="mt-8">
                        <div class="bg-white shadow rounded-lg p-6">
                            <h2 class="text-xl font-semibold text-gray-900 mb-4">Recent Notes</h2>
                            <div class="overflow-x-auto">
                                <table class="min-w-full divide-y divide-gray-200">
                                    <thead class="bg-gray-50">
                                        <tr>
                                            <th
                                                scope="col"
                                                class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider"
                                            >
                                                Title
                                            </th>
                                            <th
                                                scope="col"
                                                class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider"
                                            >
                                                Created At
                                            </th>
                                            <th
                                                scope="col"
                                                class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider"
                                            >
                                                Action
                                            </th>
                                        </tr>
                                    </thead>
                                    <tbody class="bg-white divide-y divide-gray-200">
                                        <tr v-if="notes.length === 0">
                                            <td
                                                colspan="3"
                                                class="px-6 py-4 whitespace-nowrap text-sm text-gray-500 text-center"
                                            >
                                                No notes found or still loading...
                                            </td>
                                        </tr>
                                        <tr v-for="note in notes" :key="note.id">
                                            <td
                                                class="px-6 py-4 whitespace-nowrap text-sm font-medium text-gray-900"
                                            >
                                                {{ note.title }}
                                            </td>
                                            <td
                                                class="px-6 py-4 whitespace-nowrap text-sm text-gray-500"
                                            >
                                                {{ note.createdAt }}
                                            </td>
                                            <td
                                                class="px-6 py-4 whitespace-nowrap text-sm font-medium"
                                            >
                                                <div class="flex items-center space-x-4">
                                                    <a
                                                        @click.prevent="viewNote(note.id)"
                                                        class="text-gray-400 hover:text-indigo-600"
                                                    >
                                                        <svg
                                                            xmlns="http://www.w3.org/2000/svg"
                                                            class="h-5 w-5"
                                                            viewBox="0 0 20 20"
                                                            fill="currentColor"
                                                        >
                                                            <path
                                                                d="M10 12a2 2 0 100-4 2 2 0 000 4z"
                                                            />
                                                            <path
                                                                fill-rule="evenodd"
                                                                d="M.458 10C1.732 5.943 5.522 3 10 3s8.268 2.943 9.542 7c-1.274 4.057-5.022 7-9.542 7S1.732 14.057.458 10zM14 10a4 4 0 11-8 0 4 4 0 018 0z"
                                                                clip-rule="evenodd"
                                                            />
                                                        </svg>
                                                    </a>
                                                    <a
                                                        @click.prevent="editNote(note.id)"
                                                        class="text-gray-400 hover:text-indigo-600"
                                                    >
                                                        <svg
                                                            xmlns="http://www.w3.org/2000/svg"
                                                            class="h-5 w-5"
                                                            viewBox="0 0 20 20"
                                                            fill="currentColor"
                                                        >
                                                            <path
                                                                d="M17.414 2.586a2 2 0 00-2.828 0L7 10.172V13h2.828l7.586-7.586a2 2 0 000-2.828z"
                                                            />
                                                            <path
                                                                fill-rule="evenodd"
                                                                d="M2 6a2 2 0 012-2h4a1 1 0 010 2H4v10h10v-4a1 1 0 112 0v4a2 2 0 01-2 2H4a2 2 0 01-2-2V6z"
                                                                clip-rule="evenodd"
                                                            />
                                                        </svg>
                                                    </a>
                                                    <a
                                                        @click.prevent="deleteNote(note.id)"
                                                        class="text-gray-400 hover:text-red-600"
                                                    >
                                                        <svg
                                                            xmlns="http://www.w3.org/2000/svg"
                                                            class="h-5 w-5"
                                                            viewBox="0 0 20 20"
                                                            fill="currentColor"
                                                        >
                                                            <path
                                                                fill-rule="evenodd"
                                                                d="M9 2a1 1 0 00-.894.553L7.382 4H4a1 1 0 000 2v10a2 2 0 002 2h8a2 2 0 002-2V6a1 1 0 100-2h-3.382l-.724-1.447A1 1 0 0011 2H9zM7 8a1 1 0 012 0v6a1 1 0 11-2 0V8zm5-1a1 1 0 00-1 1v6a1 1 0 102 0V8a1 1 0 00-1-1z"
                                                                clip-rule="evenodd"
                                                            />
                                                        </svg>
                                                    </a>
                                                </div>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                        </div>
                    </div>
                </div>
            </main>
        </div>
    </div>
</template>

<script lang="ts">
import { defineComponent, ref, onMounted } from 'vue'
import AppHeader from '../components/HeaderBar.vue'
import AppSideBar from '../components/SideBar.vue'
import { useRouter } from 'vue-router'


interface Note {
    id: number
    title: string
    createdAt: string
}

export default defineComponent({
    name: 'DashboardLayout',
    components: {
        AppHeader,
        AppSideBar,
    },
    setup() {
        const router = useRouter()
        const notes = ref<Note[]>([])
        const apiUrl = `${import.meta.env.VITE_API_BASE_URL}notes`

        const fetchNotes = async () => {
            try {
                const response = await fetch(`${apiUrl}`, {
                    method: 'GET',
                    headers: {
                        'Content-Type': 'application/json',
                        Authorization: `Bearer ${localStorage.getItem('token')}`,
                    },
                })

                if (!response.ok) {
                    throw new Error(`HTTP error! status: ${response.status}`)
                }

                notes.value = await response.json()
            } catch (error) {
                console.error('Failed to fetch notes:', error)
            }
        }

        const goToCreateNote = () => {
            router.push('/dashboard/note/create')
        }

        const viewNote = (id: number) => {
            router.push(`/dashboard/note/view/${id}`)
        }

        const editNote = (id: number) => {
            router.push(`/dashboard/note/update/${id}`)
        }

        const deleteNote = async (id: number) => {
            if (confirm('Are you sure you want to delete this note?')) {
                try {
                    const response = await fetch(
                        `${import.meta.env.VITE_API_BASE_URL}notes/${id}`,
                        {
                            method: 'DELETE',
                            headers: {
                                'Content-Type': 'application/json',
                                Authorization: `Bearer ${localStorage.getItem('token')}`,
                            },
                        },
                    )

                    if (!response.ok) {
                        throw new Error(`Failed to delete note: ${response.status}`)
                    }

                    notes.value = notes.value.filter((note) => note.id !== id)
                } catch (error) {
                    console.error('Error deleting note:', error)
                    alert('Failed to delete note.')
                }
            }
        }

        onMounted(() => {
            fetchNotes()
        })

        return {
            notes,
            goToCreateNote,
            viewNote,
            editNote,
            deleteNote,
        }
    },
})
</script>
