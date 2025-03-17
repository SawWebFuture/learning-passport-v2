import { createServer, Model, Factory, Registry } from "miragejs";
import { ModelDefinition } from "miragejs/-types";
import Schema from "miragejs/orm/schema";

type Todo = {
  userId: number;
  id: number;
  title: string;
  completed: boolean;
};

const TodoModel: ModelDefinition<Todo> = Model.extend({});

type AppRegistry = Registry<
  {
    todo: typeof TodoModel;
  },
  {}
>;
type AppSchema = Schema<AppRegistry>;

const StartServer = () => createServer({
  models: {
    todo: TodoModel,
  },

  factories: {
    todo: Factory.extend({
      userId(i) {
        return i
      },

      id(i) {
        return i
      },

      title() {
        const min = 1950
        const max = 2019

        return `Todo title - ${Math.floor(Math.random() * (max - min + 1)) + min}`
      },

      completed: false,
    }),
  },

  seeds(server) {
    server.createList("todo", 5)
  },

  routes() {
    this.namespace = "api";

    this.get("/todos", (schema: AppSchema) => {
      return schema.all('todo');
    });

    this.post("/todo", (schema: AppSchema, request) => {
      const attrs = JSON.parse(request.requestBody);
      return schema.create("todo", attrs);
    });

    this.del("/todo/:id", (schema: AppSchema, request) => {
      const id = request.params.id;
      schema.find('todo', id)?.destroy();
      return schema.all('todo');
    })
  },
});

export default StartServer;