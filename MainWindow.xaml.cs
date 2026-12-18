using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Web.WebView2.Wpf;

namespace Klever;

public partial class MainWindow : Window
{
    private const string HomePage = """
        <!DOCTYPE html>
        <html lang="ru">
        <head>
            <meta charset="utf-8">
            <title>Новая вкладка</title>
            <style>
                * { box-sizing: border-box; }

                body {
                    margin: 0;
                    min-height: 100vh;
                    color: white;
                    font-family: "Segoe UI", sans-serif;
                    background:
                        radial-gradient(ellipse at 50% 5%,
                            #087d67 0%, transparent 48%),
                        radial-gradient(ellipse at 80% 100%,
                            #13565b 0%, transparent 50%),
                        linear-gradient(160deg, #061727, #052d37 60%, #06151e);
                    display: flex;
                    align-items: center;
                    justify-content: center;
                }

                main {
                    width: min(620px, 90vw);
                    text-align: center;
                    margin-top: -40px;
                }

                h1 {
                    font-size: clamp(42px, 6vw, 64px);
                    margin: 0 0 35px;
                    letter-spacing: -2px;
                    text-shadow: 0 4px 25px #001b1b;
                }

                h1 span { color: #3cf0b2; }

                form {
                    display: flex;
                    background: #071c2bee;
                    border: 1px solid #37616a;
                    border-radius: 16px;
                    overflow: hidden;
                    box-shadow: 0 12px 35px #00141c88;
                }

                input {
                    flex: 1;
                    min-width: 0;
                    padding: 19px 22px;
                    background: transparent;
                    border: 0;
                    outline: 0;
                    color: white;
                    font-size: 16px;
                }

                input::placeholder { color: #90a8af; }

                form button {
                    background: transparent;
                    color: #3cf0b2;
                    border: 0;
                    padding: 0 22px;
                    font-size: 23px;
                    cursor: pointer;
                }

                .links {
                    display: flex;
                    justify-content: center;
                    flex-wrap: wrap;
                    gap: 22px;
                    margin-top: 32px;
                }

                .links a {
                    width: 70px;
                    color: white;
                    text-decoration: none;
                    font-size: 13px;
                }

                .icon {
                    display: grid;
                    place-items: center;
                    width: 54px;
                    height: 54px;
                    margin: 0 auto 9px;
                    border-radius: 16px;
                    background: #092333;
                    border: 1px solid #37616a;
                    font-size: 20px;
                    font-weight: bold;
                    transition: transform .18s, border-color .18s;
                }

                .links a:hover .icon {
                    transform: translateY(-4px);
                    border-color: #3cf0b2;
                }

                .youtube { color: #ff3155; }
                .vk { color: #48a3ff; }
                .telegram { color: #43c4ff; }
                .yandex { color: #ff5b4d; }

                footer {
                    position: fixed;
                    left: 24px;
                    bottom: 20px;
                    color: #c0dad7;
                    font-size: 14px;
                }

                #clock {
                    color: white;
                    font-size: 24px;
                    font-weight: 600;
                    margin-right: 10px;
                }
            </style>
        </head>
        <body>
            <main>
                <h1><span>☘</span> Клевер</h1>

                <form action="https://www.google.com/search" method="get">
                    <input name="q" placeholder="Поиск в интернете" autofocus>
                    <button type="submit" aria-label="Искать">⌕</button>
                </form>

                <div class="links">
