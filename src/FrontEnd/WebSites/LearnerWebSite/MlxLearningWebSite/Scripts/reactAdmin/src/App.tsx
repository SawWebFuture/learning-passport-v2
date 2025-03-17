import React, { useState } from "react";
import { useTranslation } from 'react-i18next';
import { DefaultButton, Stack, StackItem, Text, TextField } from '@fluentui/react';
import Todo from './Todo';
import StartServer from '../utils/TestUtils';

interface TodoProps {
  id: number;
  userId: number;
  title: string;
};

interface HookButtonProps {
  updateData: (arg: TodoProps[]) => void;
}

StartServer();

const HookButton = ({ updateData }: HookButtonProps): JSX.Element => {
  const getData = async () => {
    const data = await fetch('/api/todos')
      .then(response => response.json())
      .then(json => json);
    updateData(data.todos);
  }

  return (
    <div>
      <h2>Get Todos</h2>
      <DefaultButton id="get-data-btn" text="Get Data" onClick={getData} />
    </div>
  );
}

const App = (): JSX.Element => {
  const { t: translate } = useTranslation();
  const [todos, SetTodos] = useState<TodoProps[]>([]);
  const [hideInput, setHideInput] = useState<boolean>(false);
  const [textVal, setTextVal] = useState<string | undefined>('');

  const addNewTodo = async () => {
    const data = { id: todos.length, userId: todos.length, title: textVal, completed: true };
    const requestOptions = {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(data),
    };
    const response = await fetch('/api/todo', requestOptions)
      .then(response => response.json())
      .then(data => data);
    console.log(response);
  };

  // const deleteTodo = async (id: number) => {
  //   const response = await fetch(`/api/todo/${id}`, { method: 'DELETE' })
  //     .then(response => response.json())
  //     .then(data => data);
  //   SetTodos(response);
  // };

  return (
    <div className="container">
      <header>
        {translate('welcomeText')}
      </header>
      <Stack className="container" enableScopedSelectors>
        <StackItem>
          <DefaultButton id="show-btn" text="Show" onClick={() => setHideInput(false)} />
          <DefaultButton id="hide-btn" text="Hide" onClick={() => setHideInput(true)} />
        </StackItem>
        <StackItem>
          {!hideInput && <Text id="text-input">SampleText</Text>}
        </StackItem>
      </Stack>
      <Stack className="container">
        <TextField id="input-1" value={textVal} label="Enter todo" placeholder="Enter todo" onChange={(e, value) => setTextVal(value)} />

        <DefaultButton id="add-todo-btn" text="Add Todo" onClick={addNewTodo} />
      </Stack>
      <HookButton updateData={SetTodos} />
      {
        todos?.map((i) => (<Todo key={i.id} data={i} />))
      }
    </div>
  );
};

export default App;
