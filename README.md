# PhysicsLab — Unity 6000.4.8f1

Учебный проект по физике Unity. Четыре интерактивных задания, запускаемых из меню **PhysicsLab**.

## Требования

| | |
|---|---|
| Unity | **6000.4.8f1** |
| Render Pipeline | URP (Universal Render Pipeline) |
| Physics | PhysX 5 |

## Задания

### Задание 1 — Мини-боулинг
Боулинг-дорожка с 10 кеглями. Шар запускается с начальной скоростью.  
Демонстрирует: `Rigidbody`, `CapsuleCollider`, `ForceMode.VelocityChange`.

### Задание 2 — Башня из кубиков (космос)
Неоновая башня из 7 блоков, разрушаемая метеоритом.  
Демонстрирует: `Rigidbody`, масса и импульс, эмиссионные материалы URP.

### Задание 3 — Пушка
Деревянная пушка стреляет по оловянному солдатику на шахматной доске.  
Демонстрирует: `Launcher`, `ForceMode.Impulse`, иерархия объектов.

### Задание 4 — Бильярдные шары (тест производительности)
15 цветных шаров падают на дубовый паркет. Два варианта коллайдеров:
- **Тест А (Mesh Collider)** — `MeshCollider(convex=true)`, алгоритм GJK+EPA, выше нагрузка CPU
- **Тест Б (Sphere Collider)** — `SphereCollider`, аналитическое решение, минимальная нагрузка

Демонстрирует разницу `Physics.Processing` в Profiler'е.

## Запуск

1. Откройте проект в Unity 6000.4.8f1
2. В меню выберите **PhysicsLab → Задание N**
3. Нажмите **Play**

## API Unity 6 (6000.x)

```csharp
// Вместо устаревших drag / angularDrag:
rb.linearDamping  = 0.05f;
rb.angularDamping = 0.03f;

// Вместо устаревшего PhysicMaterial:
PhysicsMaterial pm = new PhysicsMaterial("Ball");

// Вместо устаревшего FindObjectOfType:
Object.FindAnyObjectByType<Light>();
```

## Структура проекта

```
Assets/
  Editor/
    PhysicsLabSetup.cs   — редакторский скрипт (меню PhysicsLab)
  Scripts/
    InitialVelocity.cs   — начальная скорость при старте
    Launcher.cs          — импульс при выстреле
  Scenes/                — создаются автоматически при запуске меню
ProjectSettings/
Packages/
```
