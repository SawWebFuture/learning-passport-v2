import React from 'react';
import { DefaultButton } from "@fluentui/react";

interface TodoProps {
  data: {
    id: number;
    userId: number;
    title: string;
  }
};

const Todo = ({ data }: TodoProps): JSX.Element => {

  const deleteTodo = async (id: number) => {
    await fetch(`/api/todo/${id}`, { method: 'DELETE' })
      .then(response => response.json())
      .then(data => data);
  };

  return (
    <div>
      <h3>Learn React</h3>
      <p>{`userId - ${data.userId} - id: ${data.id}`}</p>
      <DefaultButton className="delete-btn" text="Delete" onClick={() => deleteTodo(data.id)} />
    </div>
  )
};

export default Todo;
