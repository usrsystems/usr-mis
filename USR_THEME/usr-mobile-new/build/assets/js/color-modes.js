(() => {
	"use strict";

	const getStoredTheme = () => localStorage.getItem("theme");
	const setStoredTheme = (theme) => localStorage.setItem("theme", theme);

	const getPreferredTheme = () => {
		const storedTheme = getStoredTheme();
		if (storedTheme) {
			return storedTheme;
		}

		return window.matchMedia("(prefers-color-scheme: dark)").matches
			? "dark"
			: "light";
	};

	const setTheme = (theme) => {
		if (theme === "auto") {
			document
				.querySelectorAll(":root, .lightDarkToggle")
				.forEach((element) => {
					element.setAttribute(
						"data-color-mode-theme",
						window.matchMedia("(prefers-color-scheme: dark)").matches
							? "dark"
							: "light"
					);
				});
		} else {
			document
				.querySelectorAll(":root, .lightDarkToggle")
				.forEach((element) => {
					element.setAttribute("data-color-mode-theme", theme);
				});
		}
	};

	setTheme(getPreferredTheme());

	const modeToggler = (theme) => {
		if (!theme) {
			return;
		}

		let toggledTheme;

		if (theme === "light") {
			toggledTheme = "dark";
		} else {
			toggledTheme = "light";
		}

		return toggledTheme;
	};

	const showActiveTheme = (theme) => {
		const themeSwitcher = document.querySelector(".lightDarkToggle");

		if (!themeSwitcher) {
			return;
		}

		const btnToActive = themeSwitcher.querySelector(
			`[data-color-mode-theme-icon="${theme}"]`
		);

		themeSwitcher
			.querySelectorAll("[data-color-mode-theme-icon]")
			.forEach((element) => {
				element.classList.remove("active");
			});

		btnToActive.classList.add("active");
	};

	window
		.matchMedia("(prefers-color-scheme: dark)")
		.addEventListener("change", () => {
			const storedTheme = getStoredTheme();
			if (storedTheme !== "light" && storedTheme !== "dark") {
				setTheme(getPreferredTheme());
			}
		});

	window.addEventListener("DOMContentLoaded", () => {
		showActiveTheme(getPreferredTheme());

		document
			.querySelector(".lightDarkToggle")
			.addEventListener("click", (e) => {
				const target = e.target.closest("[data-color-mode-theme]");

				if (target) {
					const theme = target.getAttribute("data-color-mode-theme");

					const toggledTheme = modeToggler(theme);

					setStoredTheme(toggledTheme);
					setTheme(toggledTheme);
					showActiveTheme(toggledTheme);
				} else {
					console.log("No theme attribute found on the clicked element.");
				}
			});
	});
})();
