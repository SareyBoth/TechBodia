<template>
    <section class="bg-gray-50">
        <div
            class="flex flex-col items-center justify-center px-6 py-8 mx-auto min-h-screen lg:py-0"
        >
            <div class="w-full bg-white rounded-lg shadow md:mt-0 sm:max-w-lg xl:p-0">
                <div class="p-6 space-y-4 md:space-y-6 sm:p-8">
                    <h1
                        class="text-xl font-bold leading-tight tracking-tight text-gray-900 md:text-2xl"
                    >
                        Sign in to your account
                    </h1>
                    <form class="space-y-4 md:space-y-6" @submit.prevent="handleLogin">
                        <div>
                            <label
                                for="username"
                                class="block mb-2 text-sm font-medium text-gray-900"
                                >Username</label
                            >
                            <input
                                v-model="username"
                                type="text"
                                name="username"
                                id="username"
                                class="bg-gray-50 border border-gray-300 text-gray-900 sm:text-sm rounded-lg focus:ring-indigo-600 focus:border-indigo-600 block w-full p-2.5"
                                placeholder="Username"
                                required
                            />
                        </div>
                        <div>
                            <label
                                for="password"
                                class="block mb-2 text-sm font-medium text-gray-900"
                                >Password</label
                            >
                            <input
                                v-model="password"
                                type="password"
                                name="password"
                                id="password"
                                placeholder="Password"
                                class="bg-gray-50 border border-gray-300 text-gray-900 sm:text-sm rounded-lg focus:ring-indigo-600 focus:border-indigo-600 block w-full p-2.5"
                                required
                            />
                        </div>
                        <div class="flex items-center justify-between">
                            <div class="flex items-start">
                                <div class="flex items-center h-5">
                                    <input
                                        v-model="rememberMe"
                                        id="remember"
                                        aria-describedby="remember"
                                        type="checkbox"
                                        class="w-4 h-4 border border-gray-300 rounded bg-gray-50 focus:ring-3 focus:ring-indigo-300"
                                    />
                                </div>
                                <div class="ml-3 text-sm">
                                    <label for="remember" class="text-gray-500">Remember me</label>
                                </div>
                            </div>
                        </div>
                        <p v-if="errorMessage" class="text-sm text-red-600 text-center">
                            {{ errorMessage }}
                        </p>
                        <button
                            type="submit"
                            :disabled="isLoading"
                            :class="{ 'cursor-not-allowed opacity-70': isLoading }"
                            class="w-full text-white bg-indigo-600 hover:bg-indigo-700 focus:ring-4 focus:outline-none focus:ring-indigo-300 font-medium rounded-lg text-sm px-5 py-2.5 text-center transition-colors duration-200"
                        >
                            <span v-if="isLoading">Signing In...</span>
                            <span v-else>Sign in</span>
                        </button>
                        <p class="text-sm font-light text-gray-500">
                            Don’t have an account yet?
                            <a href="/register" class="font-medium text-indigo-600 hover:underline"
                                >Sign up</a
                            >
                        </p>
                    </form>
                </div>
            </div>
        </div>
    </section>
</template>

<script lang="ts">
import { defineComponent, ref } from 'vue'
import { useRouter } from 'vue-router'

export default defineComponent({
    name: 'FlowbiteLoginPage',
    setup() {
        const username = ref('')
        const password = ref('')
        const rememberMe = ref(false)
        const errorMessage = ref('')
        const isLoading = ref(false)
        const router = useRouter()

        const handleLogin = async () => {
            isLoading.value = true
            errorMessage.value = ''

            try {
                const response = await fetch(`${import.meta.env.VITE_API_BASE_URL}auth/login`, {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json',
                    },
                    body: JSON.stringify({
                        username: username.value,
                        password: password.value,
                    }),
                })

                if (!response.ok) {
                    const errorData = await response.json()
                    errorMessage.value = errorData.message || 'Login failed.'
                    isLoading.value = false
                    return
                }

                const data = await response.json()
                localStorage.setItem('token', data.token)
                router.push('/dashboard/note')
            } catch {
                errorMessage.value = 'Network error. Please try again.'
            } finally {
                isLoading.value = false
            }
        }

        return {
            username,
            password,
            rememberMe,
            errorMessage,
            isLoading,
            handleLogin,
        }
    },
})
</script>
