# 🧪 Testing Guide - ExpertUnis

Guide complet pour les tests unitaires, d'intégration et E2E du projet ExpertUnis.

---

## Architecture de test

```
api/Tests/
├── AuthControllerTests.cs          # Tests du contrôleur Auth
├── ValidationAndServiceTests.cs    # Tests des services
└── (À ajouter) IntegrationTests.cs # Tests d'intégration complets

front/
├── __tests__/                      # (À créer) Tests Jest/Vitest
│   ├── components/
│   ├── hooks/
│   └── utils/
└── playwright/                     # (À ajouter) Tests E2E
```

---

## 🔴 Tests Unitaires Backend

### Executer les tests

```bash
cd api

# Tous les tests
dotnet test

# Fichier spécifique
dotnet test Tests/AuthControllerTests.cs

# Pattern spécifique
dotnet test --filter "LoginAsync_ValidCredentials"

# Avec détail
dotnet test --verbosity detailed

# Avec rapport de couverture
dotnet test /p:CollectCoverage=true /p:CoverageFileName=report
```

### Tests existants

#### 1. AuthControllerTests.cs
```csharp
// ✅ Teste l'authentification

[Fact]
public async Task LoginAsync_ValidCredentials_ShouldReturnToken()
{
    // Arrange
    var loginRequest = new LoginRequest 
    { 
        Email = "test@test.com", 
        Password = "P@ssw0rd!" 
    };

    // Act
    var response = await _controller.Login(loginRequest);

    // Assert
    Assert.NotNull(response);
    Assert.True(response.IsSuccess);
}

[Fact]
public async Task RefreshToken_ReadsFromCookie_ShouldSucceed()
{
    // Teste que le refresh token est lu du cookie httpOnly (not body)
    // Important pour la sécurité !
}
```

#### 2. ValidationAndServiceTests.cs
```csharp
// ✅ Teste les validations et filtres

[Fact]
public async Task FilterTasksAsync_NonAdmin_ShouldRestrictByUserAndServices()
{
    // Arrange
    var userId = "non-admin-user-id";
    var allowedServices = new[] { "Service1" };

    // Act
    var result = await _taskService.FilterTasksAsync(filter, userId, allowedServices);

    // Assert - Vérifier que seules les tasks autorisées sont retournées
    Assert.NotEmpty(result);
    Assert.All(result, task => 
        Assert.Contains(allowedServices, s => s == task.AssignedService)
    );
}
```

### Ajouter un nouveau test

**Template simple teste**:
```csharp
[Fact]
public async Task MethodName_Context_ExpectedResult()
{
    // Arrange - Préparer les données
    var input = new MyInput { /* ... */ };
    var expected = "expected";

    // Act - Exécuter la fonction testée
    var result = await _service.MyMethod(input);

    // Assert - Vérifier le résultat
    Assert.Equal(expected, result);
}
```

**Template avec mock**:
```csharp
[Fact]
public async Task CreateTask_WithValidData_ShouldSaveToDb()
{
    // Arrange
    var mockLogger = new Mock<ILogger<TaskService>>();
    var mockContext = new Mock<BusinessDbContext>();
    var service = new TaskService(mockContext.Object, mockLogger.Object);
    
    var taskInput = new CreateTaskDTO { Title = "Test" };

    // Act
    var result = await service.CreateTaskAsync(taskInput);

    // Assert
    Assert.NotNull(result);
    mockContext.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
}
```

### Structure de test recommandée

```
Tests/
├── Controllers/
│   └── TasksControllerTests.cs
├── Services/
│   ├── TaskServiceTests.cs
│   ├── AuthServiceTests.cs
│   └── DashboardServiceTests.cs
├── Validators/
│   └── ValidationRulesTests.cs
├── Fixtures/
│   ├── DbFixture.cs         # In-memory DB pour tests
│   └── TestDataBuilder.cs   # Créer des données de test
└── Helpers/
    └── AssertionHelpers.cs  # Assertions personnalisées
```

---

## 🟢 Tests Frontend

### Setup Vitest

**À ajouter dans front/package.json**:
```json
{
  "scripts": {
    "test": "vitest",
    "test:ui": "vitest --ui",
    "test:coverage": "vitest --coverage"
  },
  "devDependencies": {
    "vitest": "^0.34.0",
    "@testing-library/react": "^14.0.0",
    "@testing-library/user-event": "^14.0.0",
    "jsdom": "^22.0.0"
  }
}
```

### Tests composants React

**front/__tests__/components/Login.test.tsx**:
```typescript
import { render, screen, fireEvent } from '@testing-library/react';
import Login from '@/components/Login';

describe('Login Component', () => {
  it('should render login form', () => {
    render(<Login />);
    expect(screen.getByLabelText(/email/i)).toBeInTheDocument();
    expect(screen.getByLabelText(/password/i)).toBeInTheDocument();
  });

  it('should submit credentials on form submit', async () => {
    render(<Login />);
    fireEvent.change(screen.getByLabelText(/email/i), {
      target: { value: 'admin@test.com' }
    });
    fireEvent.change(screen.getByLabelText(/password/i), {
      target: { value: 'P@ssw0rd!' }
    });
    fireEvent.click(screen.getByRole('button', /login/i));
    
    // Attendre la redirection
    await screen.findByText(/dashboard/i);
  });
});
```

### Tests API/Hooks

**front/__tests__/hooks/useUser.test.ts**:
```typescript
import { renderHook, waitFor } from '@testing-library/react';
import { useUser } from '@/hooks/useUser';

describe('useUser Hook', () => {
  it('should fetch user on mount', async () => {
    const { result } = renderHook(() => useUser());
    
    await waitFor(() => {
      expect(result.current.user).toBeDefined();
    });
  });

  it('should update user after login', async () => {
    const { result } = renderHook(() => useUser());
    
    await result.current.login('admin@test.com', 'P@ssw0rd!');
    
    expect(result.current.user?.email).toBe('admin@test.com');
  });
});
```

### Executer les tests

```bash
cd front

# Tous les tests
npm test

# Mode watch (re-run à chaque changement)
npm test -- --watch

# UI interactive
npm run test:ui

# Coverage report
npm run test:coverage
```

---

## 🔵 Tests E2E (End-to-End)

### Setup Playwright

**À ajouter dans front/package.json**:
```json
{
  "scripts": {
    "test:e2e": "playwright test",
    "test:e2e:ui": "playwright test --ui"
  },
  "devDependencies": {
    "@playwright/test": "^1.40.0"
  }
}
```

**front/playwright.config.ts**:
```typescript
import { defineConfig, devices } from '@playwright/test';

export default defineConfig({
  testDir: './e2e',
  fullyParallel: true,
  forbidOnly: !!process.env.CI,
  retries: process.env.CI ? 2 : 0,
  workers: process.env.CI ? 1 : undefined,
  use: {
    baseURL: 'http://localhost:5173',
    trace: 'on-first-retry',
  },
  webServer: {
    command: 'npm run dev',
    url: 'http://localhost:5173',
    reuseExistingServer: !process.env.CI,
  },
});
```

### Test E2E complet

**front/e2e/auth.spec.ts**:
```typescript
import { test, expect } from '@playwright/test';

test.describe('Authentication Flow', () => {
  test('complete login and logout cycle', async ({ page }) => {
    // 1. Aller au login
    await page.goto('/');
    expect(page).toHaveTitle(/login/i);

    // 2. Remplir formulaire
    await page.fill('input[name=email]', 'admin@expertunis.fr');
    await page.fill('input[name=password]', 'P@ssw0rd!');
    
    // 3. Soumettre
    await page.click('button:hasText("Login")');

    // 4. Vérifier redirection au dashboard
    await page.waitForURL('/dashboard');
    await expect(page.locator('h1')).toContainText('Dashboard');

    // 5. Vérifier que JWT est en mémoire (pas localStorage)
    const jsHandle = await page.evaluateHandle(() => {
      return localStorage.getItem('jwt');
    });
    const jwtValue = await jsHandle.jsonValue();
    expect(jwtValue).toBeNull(); // ✅ Pas dans localStorage = secure

    // 6. Logout
    await page.click('button:hasText("Logout")');
    await page.waitForURL('/');
  });

  test('invalid credentials should show error', async ({ page }) => {
    await page.goto('/');
    await page.fill('input[name=email]', 'invalid@test.com');
    await page.fill('input[name=password]', 'wrongpassword');
    await page.click('button:hasText("Login")');
    
    await expect(page.locator('text=Invalid credentials')).toBeVisible();
  });
});
```

**front/e2e/tasks.spec.ts**:
```typescript
test('non-admin user should only see their tasks', async ({ page }) => {
  // 1. Login en tant que collaborateur
  await loginAs(page, 'collab@test.com', 'password');

  // 2. Vérifier le dashboard
  await page.goto('/dashboard');

  // 3. Vérifier que seules ses tasks s'affichent
  const taskElements = page.locator('[data-testid=task-row]');
  const count = await taskElements.count();
  
  // Vérifier que chaque task appartient à l'utilisateur
  for (let i = 0; i < count; i++) {
    const userId = await taskElements.nth(i).getAttribute('data-user-id');
    expect(userId).toBe('collab-id'); // ✅ Filtrage fonctionne
  }
});
```

### Executer les tests E2E

```bash
cd front

# Tous les tests
npm run test:e2e

# UI interactive
npm run test:e2e:ui

# Spécifique
npm run test:e2e -- auth.spec.ts

# Mode debug
npm run test:e2e -- --debug
```

---

## 📊 Coverage Report

### Backend Coverage

```bash
cd api

# Installer le package
dotnet add Tests/ExpertUnis.Tests.csproj package coverlet.collector

# Générer le rapport
dotnet test /p:CollectCoverage=true /p:CoverageFileName=coverage

# Voir le rapport
# → Tests/coverage/coverage.opencover.xml
```

### Frontend Coverage

```bash
cd front
npm run test:coverage

# Voir le rapport
# → coverage/index.html (ouvrir dans le navigateur)
```

### Seuils minimums recommandés

| Type | Couverture minimale |
|------|-------------------|
| Services | 80% |
| Controllers | 70% |
| Utils | 85% |
| Components | 60% |
| **Global** | **70%** |

---

## 🔄 CI/CD Testing (GitHub Actions)

**.github/workflows/test.yml**:
```yaml
name: Tests

on: [push, pull_request]

jobs:
  backend-tests:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v2
      - uses: actions/setup-dotnet@v1
        with:
          dotnet-version: '8.0.x'
      
      - run: cd api && dotnet test
      - run: cd api && dotnet test /p:CollectCoverage=true

  frontend-tests:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v2
      - uses: actions/setup-node@v2
        with:
          node-version: '18'
      
      - run: cd front && npm install
      - run: cd front && npm test -- --run
      - run: cd front && npm run test:coverage
```

---

## ✅ Checklist avant commit

- [ ] `dotnet test` passe en local ✅
- [ ] `npm test` passe en local (quand implémenté)
- [ ] Pas d'avertissements ESLint
- [ ] Formatage correct (prettier)
- [ ] Coverage des nouvelles fonctions ≥ 70%
- [ ] Tests E2E passent (quand implémenté)

---

## 🚀 Objectif de couverture

**Phase 1** (Actuellement):
- Backend services: ~50% ✅ (tests d'auth et filtrage présents)
- Backend controllers: ~30%
- Frontend: 10% (TODO)

**Phase 2** (Roadmap):
- Backend: +20% (CRUD, validations)
- Frontend: +40% (composants, hooks)
- E2E: 10 tests clés

**Phase 3**:
- Global: 75%+
- Coverage report intégré au CI/CD

