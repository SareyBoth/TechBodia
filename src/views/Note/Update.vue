<template>
  <div class="flex h-screen bg-gray-50">
    <AppSideBar />

    <div class="flex-1 flex flex-col overflow-hidden">
      <HeaderBar />
      <main class="flex-1 overflow-x-hidden overflow-y-auto bg-gray-50">
        <div class="max-w-7xl mx-auto py-10 px-4 sm:px-6 lg:px-8">
          <h1 class="text-3xl font-bold leading-tight text-gray-900">Edit Note</h1>
          <form @submit.prevent="handleUpdateNote" class="mt-8">
            <div class="bg-white shadow rounded-lg p-6">
              <div class="space-y-6">
                <div>
                  <label for="note-title" class="block text-sm font-medium text-gray-700">Title</label>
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
                  <label for="note-content" class="block text-sm font-medium text-gray-700">Content</label>
                  <div class="mt-1">
                    <textarea id="note-content" name="note-content"></textarea>
                  </div>
                </div>
                <div class="text-right">
                  <button
                    type="submit"
                    class="inline-flex justify-center py-2 px-4 border border-transparent shadow-sm text-sm font-medium rounded-md text-white bg-indigo-600 hover:bg-indigo-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-indigo-500"
                  >
                    Update Note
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
import AppSideBar from '../../components/SideBar.vue'
import { useRoute, useRouter } from 'vue-router'

declare const tinymce: any

export default defineComponent({
  name: 'UpdateNotePage',
  components: {
    HeaderBar,
    AppSideBar,
  },
  setup() {
    const route = useRoute()
    const router = useRouter()
    const noteId = route.params.id
    const noteTitle = ref('')

    const handleUpdateNote = async () => {
      const editor = tinymce.get('note-content')

      if (!editor) {
        alert('Editor is not properly initialized. Please wait a moment and try again.')
        return
      }

      const noteContent = editor.getContent()
      if (!noteTitle.value || !noteContent) {
        alert('Please provide both a title and content.')
        return
      }

      try {
        const response = await fetch(`${import.meta.env.VITE_API_BASE_URL}notes/${noteId}`, {
          method: 'PUT',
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
          throw new Error('Failed to update note.')
        }

        alert('Note has been updated successfully!')
        router.push('/dashboard/note')
      } catch (error) {
        console.error('Error updating note:', error)
        alert('An error occurred while updating the note.')
      }
    }

    onMounted(async () => {
      try {
        const response = await fetch(`${import.meta.env.VITE_API_BASE_URL}notes/${noteId}`, {
          headers: {
            Authorization: `Bearer ${localStorage.getItem('token')}`,
          },
        })

        if (!response.ok) {
          throw new Error('Failed to fetch note data.')
        }

        const data = await response.json()
        noteTitle.value = data.title

        if (typeof tinymce !== 'undefined') {
          tinymce.init({
            selector: '#note-content',
            plugins:
              'anchor autolink charmap codesample emoticons image link lists media searchreplace table visualblocks wordcount',
            toolbar:
              'undo redo | blocks fontfamily fontsize | bold italic underline strikethrough | link image media table | align lineheight | numlist bullist indent outdent | emoticons charmap | removeformat',
            height: 400,
            menubar: false,
            setup: (editor: any) => {
              editor.on('init', () => {
                editor.setContent(data.content || '')
              })
            },
          })
        }
      } catch (error) {
        console.error('Failed to load note:', error)
        alert('Could not load note data.')
      }
    })

    onBeforeUnmount(() => {
      if (typeof tinymce !== 'undefined' && tinymce.get('note-content')) {
        tinymce.remove('#note-content')
      }
    })

    return {
      noteTitle,
      handleUpdateNote,
    }
  },
})
</script>
