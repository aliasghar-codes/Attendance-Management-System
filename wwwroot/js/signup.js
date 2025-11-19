const form = document.querySelector("form");

form.addEventListener("submit", e => {

    e.preventDefault();
    const formData = new FormData(form);

    fetch('/api/auth/signup', {
        method: 'POST',
        body: formData
    })
        .then(response => {
        return response.json().then(data => ({ ok: response.ok, data }));
        })
        .then(({ ok, data }) => {
            if (ok) {
                window.location.href = data.redirectUrl;
            } else {
                console.log(data);
            }
        })
        .catch(error => {
            console.error("Signup error:", error);
        });
})