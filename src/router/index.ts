import { createRouter, createWebHistory } from 'vue-router'
import HomeView from '../views/HomeView.vue'
import LoginView from '../views/Login.vue'
import RegisterView from '../views/Register.vue'
import Dashboard from '../views/Dashboard.vue'
import NoteCreate from '../views/Note/Create.vue'
import NoteUpdate from '../views/Note/Update.vue'
import NoteView from '../views/Note/View.vue'

const router = createRouter({
    history: createWebHistory(import.meta.env.BASE_URL),
    routes: [
        {
            path: '/',
            name: 'home',
            component: HomeView,
        },
        {
            path: '/login',
            name: 'login',
            component: LoginView,
        },
        {
            path: '/register',
            name: 'register',
            component: RegisterView,
        },
        {
            path: '/dashboard/note',
            name: 'dashboard',
            component: Dashboard,
        },
        {
            path: '/dashboard/note/create',
            name: 'note-create',
            component: NoteCreate,
        },
        {
            path: '/dashboard/note/update/:id',
            name: 'note-update',
            component: NoteUpdate,
            props: true,
        },
        {
            path: '/dashboard/note/view/:id',
            name: 'note-view',
            component: NoteView,
            props: true,
        },
    ],
})

router.beforeEach((to, from, next) => {
    const publicPages = ['/login', '/register']
    const token = localStorage.getItem('token')

    if (to.path === '/') {
        return token ? next('/dashboard/note') : next('/login')
    }

    if (!publicPages.includes(to.path) && !token) {
        return next('/login')
    }

    next()
})

export default router
