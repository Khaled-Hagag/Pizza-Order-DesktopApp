# Pizza Order App

A Windows Forms (.NET Framework 4.8) application for ordering pizza with size, toppings, crust type, and dining options.

## Features

- Choose pizza **Size** (Small / Medium / Large)
- Select **Toppings** (Extra Cheese, Onion, Mushrooms, Olives, Tomatoes, Green Peppers)
- Pick **Crust Type** (Thin / Thick)
- Choose **Where to Eat** (Eat In / Take Out)
- Real-time **Order Summary** with total price
- **Invoice** form with print preview after placing an order
- **Reset Form** to clear selections

## How to Use

1. Select your pizza preferences from the available options
2. View the order summary on the right panel
3. Click **Order Pizza** to confirm
4. Review the **Invoice** and click **Print** for a print preview
5. Click **Reset Form** to start a new order

## Technical Details

- **Framework**: .NET Framework 4.8
- **Language**: C#
- **UI**: Windows Forms
- **Build**: Visual Studio 2022 / MSBuild


<img width="1762" height="865" alt="Screenshot 2026-07-05 021649" src="https://github.com/user-attachments/assets/a17074c7-97b3-40d5-a3d8-702fecb36570" />

## Project Structure

```
Pizza/
├── Form1.cs              # Main form logic
├── Form1.Designer.cs     # Main form UI layout
├── InvoiceForm.cs        # Invoice form logic + printing
├── InvoiceForm.Designer.cs # Invoice form UI layout
├── Program.cs            # Entry point
└── Pizza.csproj          # Project file
```
