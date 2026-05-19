# Calculadora de IMC - .NET MAUI

## Sobre o Projeto

Este aplicativo foi desenvolvido utilizando .NET MAUI com o objetivo de calcular o IMC (Índice de Massa Corporal) do usuário.

O usuário informa:

* Altura
* Peso

Ao clicar no botão **Calcular**, o aplicativo:

1. Calcula o IMC
2. Exibe o resultado
3. Mostra a classificação corporal

## Conteúdos Aprendidos

Durante o desenvolvimento deste projeto foram aprendidos os seguintes conceitos:

### Interface gráfica com XAML

Uso de componentes como:

* Label
* Entry
* Button
* StackLayout

### Programação em C#

* Conversão de texto para número (`Convert.ToDouble`)
* Estruturas condicionais (`if`, `else if`, `else`)
* Manipulação de eventos
* Variáveis e operações matemáticas

### Desenvolvimento Mobile com .NET MAUI

* Criação de páginas
* Associação entre XAML e código C#
* Exibição de mensagens usando `DisplayAlert`

---

##  Fórmula do IMC

O cálculo do IMC é realizado utilizando a fórmula:

IMC = peso / (altura * altura)

---

## Classificações Utilizadas

* Abaixo de 18.5 → Baixo Peso
* Entre 18.5 e 24.99 → Normal
* Entre 25 e 29.99 → Sobrepeso
* Acima de 30 → Obesidade

---

## Como Executar o Projeto

1. Clone o repositório
2. Abra o projeto no Visual Studio 2026
3. Execute o projeto em um emulador Android ou Windows

---

## Estrutura do Projeto

* `MainPage.xaml` → Interface do aplicativo
* `MainPage.xaml.cs` → Lógica do cálculo do IMC

---

Projeto desenvolvido para a disciplina de Programação para Dispositivos Móveis II com .NET MAUI.
