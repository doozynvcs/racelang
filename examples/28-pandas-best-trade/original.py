# The Python script that main.race rewrites. Run it from this folder: python original.py
import pandas as pd


def main():
    prices = pd.read_csv("trades.csv")["price"].to_list()

    best = 0.0
    for i in range(len(prices)):
        for j in range(i + 1, len(prices)):
            best = max(best, prices[j] - prices[i])

    print(f"Best trade: {best}")


main()
