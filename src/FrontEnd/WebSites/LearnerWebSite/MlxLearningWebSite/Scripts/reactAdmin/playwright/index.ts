// Import styles, initialize component theme here.
// import '../src/common.css';

import { beforeMount } from '@playwright/experimental-ct-react/hooks';
import { createServer } from "miragejs";

beforeMount(async ({ hooksConfig }: any) => {
  createServer({
    routes() {
      this.get("/api/todos", () => ({ todos: hooksConfig.todos })),
      this.post("/api/todo", () => ({ todo: hooksConfig.todo })),
      this.del("/todo/:id", () => ({ isDone: true }))
    },
  });
});
