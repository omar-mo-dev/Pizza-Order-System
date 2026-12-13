# Pizza Order System – C# Windows Forms

Pizza Order System is a desktop application built with C# and Windows Forms that allows users to customize a pizza order by selecting its size, crust type, toppings, and dining option. The application calculates the total price dynamically, displays the selected options, and provides an order confirmation process.

## Features

- **Pizza Size Selection:** Choose between Small, Medium, and Large sizes.
- **Crust Type Selection:** Choose between Thin and Thick crust options, each with its own price.
- **Toppings Selection:** Select multiple toppings, including Beef, Shrimp, Cheese, Chicken, Sausages, and Seafood.
- **Dining Option Selection:** Choose between Eat In and Takeout.
- **Dynamic Price Calculation:** Recalculates and updates the displayed total price whenever selections change.
- **Order Confirmation:** Displays a confirmation dialog before placing the order and disables selection controls after confirmation.
- **Form Reset:** Restores default selections, updates displayed information, and re-enables the controls for a new order.

## Edge Cases & Validation

- **No Toppings Selected:** Displays `No Toppings` when no topping checkboxes are selected.
- **Order Cancellation:** Displays a warning message (`You must confirm your order`) when the user cancels the order confirmation dialog.
- **Post-Confirmation Lock:** Disables the size, crust, toppings, and dining group boxes along with the Order button once the order is confirmed, preventing further changes until reset.

## Code Organization & Architecture

The application follows an event-driven Windows Forms structure centered around the main form and application entry point.

### Main

- **Program.cs:** Contains the application's entry point, initializes Windows Forms settings, and launches `Form1`.

### UI Screens

The presentation layer is implemented using Windows Forms with a single main form managing the ordering workflow.

- **Form1.cs:** Handles control event handlers, price calculation methods, display label updates (`Result`, `SizeResult`, `TypeResult`, `ToppingsResult`, `EatPlaceResult`), order confirmation dialogs, and form reset operations.

## Implementation Details

- **Event-Driven Programming:** Uses `CheckedChanged` and `Click` events across radio buttons, checkboxes, and buttons to respond to user actions.
- **Price Calculation:** Calculates size, crust, and toppings prices in dedicated methods and combines them in `TotalPrice()`.
- **Data Types and Conversion:** Uses `float` for price values and `Convert.ToSingle()` to read numeric values stored in control `Tag` properties.
- **UI State Management:** Uses `DisableAll()` to disable selection controls after order confirmation and `ResetForm()` to restore default selections, refresh displayed information, and re-enable controls.

## Technologies & Tools

- **Programming Language:** C#
- **Framework:** Windows Forms
- **IDE / Tools:** Microsoft Visual Studio

## Requirements

- Windows operating system.
- Microsoft Visual Studio with Windows Forms support.

## Installation & How to Run

1. Clone or download the repository from GitHub.
2. Open the solution file in Microsoft Visual Studio.
3. Build the project.
4. Run the application using Visual Studio.

**Note:** Windows Forms applications require a Windows environment.

## Usage

1. Launch the application.
2. Select the pizza size, crust type, toppings, and dining option.
3. Review the selected options and calculated total price.
4. Click the Order button and confirm the order in the dialog.
5. Use the Reset button to restore the default selections and start a new order.

## Project Purpose

Built to practice C# and Windows Forms event handling, basic UI state management, and dynamic price calculation in a desktop application.

---

*Note: This is an educational practice project with no persistent storage or external ordering service.*
