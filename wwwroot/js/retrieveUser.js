fetch("/api/auth/GetUserData")
  .then((response) => {
    if (!response.ok) {
      throw new Error("Network response was not ok: " + response.status);
    }
    return response.json();
  })
  .then((data) => {
    const userNameElement = document.getElementById("userName");
    if (userNameElement) {
      userNameElement.textContent = data.username;
    }
  })
  .catch((error) => {
    console.error("Fetch error:", error);
  });
