<template>
    <div class="flex h-screen bg-gray-50">
        <aside class="hidden md:flex flex-col w-64 bg-white border-r border-gray-200">
            <nav class="flex-1 px-2 py-4 space-y-1">
                <a
                    href="#"
                    class="flex items-center px-4 py-2 text-sm font-medium text-gray-700 hover:bg-gray-100 rounded-lg"
                >
                    <svg class="h-6 w-6 mr-3" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                        <path
                            stroke-linecap="round"
                            stroke-linejoin="round"
                            stroke-width="2"
                            d="M3 12l2-2m0 0l7-7 7 7M5 10v10a1 1 0 001 1h3m10-11l2 2m-2-2v10a1 1 0 01-1 1h-3m-6 0a1 1 0 001-1v-4a1 1 0 011-1h2a1 1 0 011 1v4a1 1 0 001 1m-6 0h6"
                        />
                    </svg>
                    Dashboard
                </a>
            </nav>
        </aside>

        <div class="flex-1 flex flex-col overflow-hidden">
            <HeaderBar />
            <main class="flex-1 overflow-x-hidden overflow-y-auto bg-gray-50">
                <div class="max-w-7xl mx-auto py-10 px-4 sm:px-6 lg:px-8">
                    <h1 class="text-3xl font-bold leading-tight text-gray-900">Add New Note</h1>
                    <form @submit.prevent="handleSaveNote" class="mt-8">
                        <div class="bg-white shadow rounded-lg p-6">
                            <div class="space-y-6">
                                <div>
                                    <label
                                        for="note-title"
                                        class="block text-sm font-medium text-gray-700"
                                        >Title</label
                                    >
                                    <input
                                        v-model="noteTitle"
                                        type="text"
                                        name="note-title"
                                        id="note-title"
                                        class="mt-1 block w-full border border-gray-300 rounded-md shadow-sm py-2 px-3 focus:outline-none focus:ring-indigo-500 focus:border-indigo-500 sm:text-sm"
                                        placeholder="Enter your note title"
                                        required
                                    />
                                </div>
                                <div>
                                    <label
                                        for="note-content"
                                        class="block text-sm font-medium text-gray-700"
                                        >Content</label
                                    >
                                    <div class="mt-1">
                                        <textarea id="note-content" name="note-content"></textarea>
                                    </div>
                                </div>
                                <div class="text-right">
                                    <button
                                        type="submit"
                                        class="inline-flex justify-center py-2 px-4 border border-transparent shadow-sm text-sm font-medium rounded-md text-white bg-indigo-600 hover:bg-indigo-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-indigo-500"
                                    >
                                        Save Note
                                    </button>
                                </div>
                            </div>
                        </div>
                    </form>
                </div>
            </main>
        </div>
    </div>
</template>

<script lang="ts">
import { defineComponent, ref, onMounted, onBeforeUnmount } from 'vue'
import HeaderBar from '../../components/HeaderBar.vue'
import { useRouter } from 'vue-router'

declare const tinymce: any

export default defineComponent({
    name: 'CreateNotePage',
    components: {
        HeaderBar,
    },
    setup() {
        const router = useRouter()
        const noteTitle = ref('')

        const handleSaveNote = async () => {
            if (typeof tinymce !== 'undefined') {
                const noteContent = tinymce.get('note-content')?.getContent()
                if (!noteTitle.value || !noteContent) {
                    alert('Please provide both a title and content for the note.')
                    return
                }

                try {
                    const response = await fetch(`${import.meta.env.VITE_API_BASE_URL}notes`, {
                        method: 'POST',
                        headers: {
                            'Content-Type': 'application/json',
                            Authorization: `Bearer ${localStorage.getItem('token')}`,
                        },
                        body: JSON.stringify({
                            title: noteTitle.value,
                            content: noteContent,
                        }),
                    })

                    if (!response.ok) {
                        throw new Error(`Failed to save note: ${response.status}`)
                    }

                    alert('Note has been saved successfully!')
                    router.push('/dashboard/note')
                } catch (error) {
                    console.error('Error saving note:', error)
                    alert('An error occurred while saving the note.')
                }
            } else {
                alert('Editor is not available.')
            }
        }

        onMounted(() => {
            if (typeof tinymce !== 'undefined') {
                tinymce.init({
                    selector: '#note-content',
                    plugins:
                        'anchor autolink charmap codesample emoticons image link lists media searchreplace table visualblocks wordcount',
                    toolbar:
                        'undo redo | blocks fontfamily fontsize | bold italic underline strikethrough | link image media table | align lineheight | numlist bullist indent outdent | emoticons charmap | removeformat',
                    height: 400,
                    menubar: false,
                    apiKey: 'dot8j3oesjdf9iyxqpf9yjugntrjzdhk0bpyrd6hthq6xtq2',
                })
            }
        })

        onBeforeUnmount(() => {
            if (typeof tinymce !== 'undefined' && tinymce.get('note-content')) {
                tinymce.remove('#note-content')
            }
        })

        return {
            noteTitle,
            handleSaveNote,
        }
    },
})
</script>
