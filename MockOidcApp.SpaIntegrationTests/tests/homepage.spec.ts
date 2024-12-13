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
    throw new Error("Not implemented - How can we login with Entra credentials when the login page could change at any time?");

    await expect(page.getByTestId("auth-button")).toHaveText("Logout");
    await expect(page.getByTestId("welcome-message")).toHaveText("Hello Frank Gardner");
  });
});
