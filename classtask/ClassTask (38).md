# 📝 Task — Abstract & Virtual Methods (C#)


### Order Processing System


## 🇬🇧 English

### 🎯 Goal

Understand how **abstract methods** and **virtual methods** are used together in object-oriented design.

---

## 📌 Scenario

You are developing an **order processing system** for an online shop.

Each order contains:

* A list of products
* Each product has:

  * `Price`
  * `Quantity`

---

## 📦 Product

Before creating orders, you must define a **Product** entity.

### Product characteristics

Each product must contain:

* `Price` — the price of **one unit** of the product
* `Quantity` — the number of units ordered

### Constructor rules

A product:

* **must be created** with both `Price` and `Quantity`
* cannot exist without these values

This guarantees that every product in an order is valid.

---

## 🧱 Base Abstract Class — `Order`

The `Order` class represents a **generic order** and must be **abstract**.

### Properties (conceptual)

* `OrderNumber`
* `Products`
  A collection of `Product` objects

The `Order` class does **not store prices directly**,
instead it uses the `Products` collection to calculate totals.

---

## 🔧 Methods

### 1️⃣ `CalculateTotal()` — **abstract**

#### Purpose

Calculates the **total price of the order BEFORE discount**.

#### Rules

* The base class **does not know** how to calculate the total
* Every derived class **must implement** this method

#### Formula

```
Total = Σ (Price × Quantity)
```

Each order type may:

* Add extra costs (delivery, service fee)
* Use different calculation logic

---

### 2️⃣ `ApplyDiscount(total)` — **virtual**

#### Purpose

Applies a **discount** to the calculated total.

#### Default Discount Rule (Base Class)

* If `total` ≥ 100
  → apply **10% discount**
* If `total` < 100
  → no discount

#### Formula

```
DiscountedTotal = total − (total × 0.10)
```

#### Important

* Derived classes **may override** this method
* Overriding is **optional**

---

### 3️⃣ `PrintOrderInfo()` — implemented

#### Purpose

Prints:

* Order number
* Final price (after discount)

This method is shared by **all** order types.

---

## 🧬 Derived Classes

### 🟦 `OnlineOrder`

#### Responsibilities

* ✔️ Must implement `CalculateTotal()`
* 🔄 May override `ApplyDiscount()`

#### Calculation Rules

* Calculates product total using:

  ```
  Σ (Price × Quantity)
  ```
* Adds a **delivery fee** of `5`
* Uses:

  * **15% discount** if total ≥ 100
  * No discount otherwise

---

### 🟦 `StoreOrder`

#### Responsibilities

* ✔️ Must implement `CalculateTotal()`
* ❌ Does NOT override `ApplyDiscount()`

#### Calculation Rules

* Calculates product total using:

  ```
  Σ (Price × Quantity)
  ```
* Does **not** add delivery fee
* Uses the **default discount logic** from `Order`

---

## ✅ Expected Student Actions

The student must:

1. Create a `Product` class with:

   * `Price`
   * `Quantity`
   * constructor with required parameters
2. Store products inside an order
3. Implement `CalculateTotal()` in each derived order class
4. Understand:

   * why total calculation is **abstract**
   * why discount logic is **virtual**
5. Use polymorphism to process different order types

---

## 🇷🇺 Русский

### 🎯 Цель

Понять совместное использование **абстрактных** и **виртуальных** методов.

---

## 📌 Описание

Вы разрабатываете систему обработки заказов интернет-магазина.

Каждый заказ содержит:

* список товаров
* каждый товар имеет:

  * цену (`Price`)
  * количество (`Quantity`)

---

## 📦 Товар (`Product`)

Каждый товар:

* содержит цену одного элемента
* содержит количество элементов
* создаётся **только** с ценой и количеством

---

## 🧱 Абстрактный класс `Order`

### Свойства

* `OrderNumber`
* `Products` — коллекция объектов `Product`

---

### Методы

#### `CalculateTotal()` — **абстрактный**

* Рассчитывает сумму заказа **до скидки**
* Формула:

  ```
  Σ (Цена × Количество)
  ```

---

#### `ApplyDiscount(total)` — **виртуальный**

* ≥ 100 → скидка 10%
* < 100 → без скидки

---

#### `PrintOrderInfo()`

* Выводит номер заказа и итоговую сумму

---

## 🧬 Классы-наследники

### `OnlineOrder`

* Добавляет доставку = 5
* Использует скидку **15%**
* Переопределяет `ApplyDiscount()`

### `StoreOrder`

* Не добавляет доставку
* Использует стандартную скидку

---

## 🇹🇯 Тоҷикӣ

### 🎯 Ҳадаф

Фаҳмидани истифодаи якҷояи **abstract** ва **virtual** методҳо.

---

## 📌 Шарҳ

Ҳар як фармоиш дорои:

* рӯйхати молҳо
* ҳар мол:

  * нарх (`Price`)
  * миқдор (`Quantity`)

---

## 📦 `Product`

* Нарх ва миқдор дорад
* Бе ин параметрҳо сохта намешавад

---

## 🧱 Синфи абстрактии `Order`

* `Products` — рӯйхати `Product`

---

### Методҳо

#### `CalculateTotal()` — abstract

```
Σ (Price × Quantity)
```

---

#### `ApplyDiscount(total)` — virtual

* ≥ 100 → тахфиф 10%
* < 100 → тахфиф нест

---

## 🧬 Синфҳои ҳосилшуда

### `OnlineOrder`

* +5 арзиши интиқол
* Тахфиф 15%
* Override мекунад

### `StoreOrder`

* Интиқол надорад
* Тахфифи стандартӣ

---

## 🧠 Ключевая мысль (ОЧЕНЬ ВАЖНО)

> 🔹 **abstract** — «Ман намедонам, чӣ гуна ҳисоб кунам»
> 🔹 **virtual** — «Ин стандарт аст, аммо метавон тағйир дод»
