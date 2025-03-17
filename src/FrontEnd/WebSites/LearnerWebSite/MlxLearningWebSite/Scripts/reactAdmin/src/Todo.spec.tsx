import { test, expect } from '@playwright/experimental-ct-react';
import React from 'react';
import Todo from './Todo';
import { TODOS } from '../utils/Constants';

test.use({ viewport: { width: 500, height: 500 } });

test('should render todo', async ({ mount }) => {
  const item = TODOS[0];
  const component = await mount(<Todo data={item} />);
  await expect(component).toContainText(`userId - ${item.userId} - id: ${item.id}`);
});

test('should work delete api in todo', async ({ mount, page }) => {
  const item = TODOS[0];
  const component = await mount(<Todo data={item} />);
  await component.locator('.delete-btn').first().click();
  const response = await page.request.delete("/api/todo/0");
  await expect(response).toBeOK();
});
