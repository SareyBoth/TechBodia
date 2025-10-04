<template>
  <section class="bg-gray-50">
    <div
      class="flex flex-col items-center justify-center px-6 py-8 mx-auto min-h-screen lg:py-0"
    >
      <a href="#" class="flex items-center mb-6 text-2xl font-semibold text-gray-900">
        <img
          class="w-8 h-8 mr-2"
          src="https://flowbite.s3.amazonaws.com/blocks/marketing-ui/logo.svg"
          alt="logo"
        />
        YourApp
      </a>
      <div class="w-full bg-white rounded-lg shadow md:mt-0 sm:max-w-lg xl:p-0">
        <div class="p-6 space-y-4 md:space-y-6 sm:p-8">
          <h1
            class="text-xl font-bold leading-tight tracking-tight text-gray-900 md:text-2xl"
          >
            Create an account
          </h1>
          <form class="space-y-4 md:space-y-6" @submit.prevent="handleRegister">
            <div>
              <label for="name" class="block mb-2 text-sm font-medium text-gray-900"
                >Your name</label
              >
              <input
                v-model="name"
                type="text"
                name="name"
                id="name"
                class="bg-gray-50 border border-gray-300 text-gray-900 sm:text-sm rounded-lg focus:ring-indigo-600 focus:border-indigo-600 block w-full p-2.5"
                placeholder="Username"
                required
              />
            </div>
            <div>
              <label for="email" class="block mb-2 text-sm font-medium text-gray-900"
                >Your email</label
              >
              <input
                v-model="email"
                type="email"
                name="email"
                id="email"
                class="bg-gray-50 border border-gray-300 text-gray-900 sm:text-sm rounded-lg focus:ring-indigo-600 focus:border-indigo-600 block w-full p-2.5"
                placeholder="Email"
                required
              />
            </div>
            <div>
              <label for="password" class="block mb-2 text-sm font-medium text-gray-900"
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
            <div>
              <label
                for="confirm-password"
                class="block mb-2 text-sm font-medium text-gray-900"
                >Confirm password</label
              >
              <input
                v-model="confirmPassword"
                type="password"
                name="confirm-password"
                id="confirm-password"
                placeholder="Confirm password"
                class="bg-gray-50 border border-gray-300 text-gray-900 sm:text-sm rounded-lg focus:ring-indigo-600 focus:border-indigo-600 block w-full p-2.5"
                required
              />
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
              <span v-if="isLoading">Creating Account...</span>
              <span v-else>Create an account</span>
            </button>
            <p class="text-sm font-light text-gray-500">
              Already have an account?
              <router-link to="/login" class="font-medium text-indigo-600 hover:underline"
                >Login here</router-link
              >
            </p>
          </form>
        </div>
      </div>
    </div>
  </section>
</template>

<script lang="ts">
import { defineComponent, ref } from "vue";
import { useRouter } from "vue-router";

export default defineComponent({
  name: "RegisterPage",
  setup() {
    const router = useRouter();
    const name = ref("");
    const email = ref("");
    const password = ref("");
    const confirmPassword = ref("");
    const errorMessage = ref("");
    const isLoading = ref(false);

    const handleRegister = async () => {
      isLoading.value = true;
      errorMessage.value = "";

      if (password.value !== confirmPassword.value) {
        errorMessage.value = "Passwords do not match.";
        isLoading.value = false;
        return;
      }

      try {
        const response = await fetch("http://localhost:5131/auth/register", {
          method: "POST",
          headers: {
            "Content-Type": "application/json",
          },
          body: JSON.stringify({
            username: name.value,
            email: email.value,
            password: password.value,
          }),
        });

        if (!response.ok) {
          const errorData = await response.json();
          throw new Error(errorData.message || "Failed to register.");
        }

        alert("Registration successful! Please log in.");
        router.push("/login");
      } catch (error: any) {
        errorMessage.value = error.message || "An error occurred during registration.";
        console.error("Registration error:", error);
      } finally {
        isLoading.value = false;
      }
    };

    return {
      name,
      email,
      password,
      confirmPassword,
      errorMessage,
      isLoading,
      handleRegister,
    };
  },
});
</script>
