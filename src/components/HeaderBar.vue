<template>
    <header class="bg-white border-b border-gray-200">
        <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
            <div class="flex justify-between h-16">
                <div class="flex items-center"></div>
                <div class="flex items-center">
                    <button
                        @click="handleLogout"
                        class="text-sm font-medium text-gray-500 hover:text-indigo-600"
                    >
                        Sign out
                    </button>
                </div>
            </div>
        </div>
    </header>
</template>

<script lang="ts">
import { defineComponent } from 'vue'
import { useRouter } from 'vue-router'

export default defineComponent({
    name: 'HeaderBar',
    setup() {
        const router = useRouter()

        const handleLogout = () => {
            localStorage.removeItem('token')
            router.push('/login')
        }

        return {
            handleLogout,
        }
    },
})
</script>
