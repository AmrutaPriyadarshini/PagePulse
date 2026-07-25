const btn = document.getElementById("auditBtn");

btn.addEventListener("click", auditWebsite);

async function auditWebsite() {

    const url = document.getElementById("urlInput").value.trim();

    const loading = document.getElementById("loading");
    const errorBox = document.getElementById("errorBox");
    const result = document.getElementById("resultSection");

    errorBox.classList.add("d-none");
    result.classList.add("d-none");

    if (url === "") {

        showError("Please enter a website URL.");

        return;
    }

    loading.classList.remove("d-none");

    btn.disabled = true;

    try {

        const response = await fetch("/api/audit", {

            method: "POST",

            headers: {
                "Content-Type": "application/json"
            },

            body: JSON.stringify({
                url: url
            })

        });

        const data = await response.json();

        loading.classList.add("d-none");

        btn.disabled = false;

        if (!response.ok) {

            showError(data.error);

            return;
        }

        document.getElementById("httpStatus").innerText =
            data.httpStatus;

        document.getElementById("responseTime").innerText =
            data.responseTime + " ms";

        document.getElementById("pageTitle").innerText =
            data.pageTitle;

        document.getElementById("metaDescription").innerText =
            data.metaDescription;

        document.getElementById("h1Count").innerText =
            data.h1Count;

        document.getElementById("imagesWithoutAlt").innerText =
            data.imagesWithoutAlt;

        document.getElementById("wordCount").innerText =
            data.wordCount;

        result.classList.remove("d-none");

    }

    catch {

        loading.classList.add("d-none");

        btn.disabled = false;

        showError("Unable to connect to server.");
    }

}

function showError(message) {

    const errorBox = document.getElementById("errorBox");

    errorBox.innerText = message;

    errorBox.classList.remove("d-none");

}