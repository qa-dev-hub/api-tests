import { test, expect } from '@playwright/test';

test('home loads', async ({ page, baseURL }) => {
  await page.goto(baseURL!);
  await expect(page).toHaveTitle(/.+/);
});
