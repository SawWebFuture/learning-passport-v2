import { test, expect } from '@playwright/experimental-ct-react';
import React from 'react';
import App from './App';
import { TODOS } from '../utils/Constants';

test.use({ viewport: { width: 500, height: 500 } });

test('should load component', async ({ mount }) => {
  const component = await mount(<App />);
  await expect(component).toContainText('welcomeText');
});

test('should work hide and show text', async ({ mount }) => {
  const component = await mount(<App />);
  await expect(component.locator('#text-input')).toBeVisible();
  await component.locator('#hide-btn').click();
  await expect(component.locator('#text-input')).toBeHidden();
  await component.locator('#show-btn').click();
  await expect(component.locator('#text-input')).toBeVisible();
});

test('should work input component', async ({ mount }) => {
  const sampleText = "test input";
  const component = await mount(<App />);
  const inputComp = component.locator('#input-1');
  await inputComp.type(sampleText, { delay: 100 });
  expect(await inputComp.inputValue()).toEqual(sampleText);
});

test("should work get api", async ({ mount, page }) => {
  const component = await mount(<App />, {
    hooksConfig: {
      todos: TODOS
    }
  });
  await component.locator('#get-data-btn').click();
  const response = await page.request.get("/api/todos");
  await expect(response).toBeOK();
  await expect(component).toContainText(`userId - ${TODOS[0].userId} - id: ${TODOS[0].id}`);
});

test("should work post api", async ({ mount, page }) => {
  const newTodo = { id: 5, userId: 5, title: "test", completed: true };
  const component = await mount(<App />, {
    hooksConfig: {
      todo: newTodo,
      todos: [...TODOS, newTodo]
    }
  });
  const inputComp = component.locator('#input-1');
  await inputComp.type(newTodo.title, { delay: 100 });
  const [postResponse] = await Promise.all([
    page.request.post("/api/todo"),
    component.locator('#add-todo-btn').click(),
    component.locator('#get-data-btn').click(),
  ]);

  await expect(postResponse).toBeOK();
  await expect(component).toContainText(`userId - ${newTodo.userId} - id: ${newTodo.id}`);
});
