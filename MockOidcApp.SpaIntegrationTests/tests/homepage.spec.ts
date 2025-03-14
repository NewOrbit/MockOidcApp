import { test, expect } from '@playwright/test';
import { describe } from 'node:test';

describe('Homepage', () => {
  test('has welcome when not authenticated', async ({ page }) => {
    await page.goto('/');

    await expect(page.getByTestId("auth-button")).toHaveText("Login");
  });

  test('has welcome {name} when authenticated', async ({ page }) => {
    await page.goto('/');

    const button = await page.getByTestId("auth-button");
    await button.waitFor();
    await button.click();
    await page.getByRole('textbox', { name: 'Username' }).fill("admin@test.com");
    await page.getByRole('textbox', { name: 'Password' }).fill("Password123");
    await page.getByRole('button', { name: 'Login' }).click();

    await expect(page.getByTestId("auth-button")).toHaveText("Logout");
    await expect(page.getByTestId("welcome-message")).toHaveText("Hello Frank Gardner");
  });
});
