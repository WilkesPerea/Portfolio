<nav class="bg-cetaceanBlue text-beige text-2xl fixed w-full z-20 top-0 start-0 border-none rounded-b-3xl">
    <div class="w-full flex flex-wrap items-center justify-between p-4">

        <a href="{{ route('Admin.AdminLogin') }}" class="flex items-center space-x-3 rtl:space-x-reverse"
            title="Admin Login">
            <img src="{{ asset('storage/extra_update_images/HornetIconBeige.png') }}" alt="hollowKnightIcons"
                class="h-12 w-8" />
        </a>

        <div class="flex items-center justify-center md:order-2">
            <a href="{{ route('reservations.create') }}"
                class="font-body font-bold border-none bg-roseWood rounded px-3 py-2 hover:text-white">Boek een
                tafel</a>

            <button data-collapse-toggle="navbar-cta" id="hamburger" type="button"
                class="inline-flex items-center hover:text-white p-2 ml-3 w-12 h-12 justify-center text-sm text-body rounded-base md:hidden"
                aria-controls="navbar-cta" aria-expanded="false">
                <svg class="w-6 h-6" aria-hidden="true" xmlns="http://www.w3.org/2000/svg" width="24" height="24"
                    fill="none" viewBox="0 0 24 24">
                    <path stroke="currentColor" stroke-linecap="round" stroke-width="2" d="M5 7h14M5 12h14M5 17h14" />
                </svg>
            </button>
        </div>

        <div class="items-center justify-between hidden w-full md:flex md:w-auto md:order-1" id="navbarExtend">
            <ul
                class="flex rounded-xl flex-row justify-around pt-1 md:p-0 mt-3 font-medium rounded-base bg-transparent md:space-x-8 md:flex-row md:mt-0">
                <li class="border-t md:border-none hover:bg-beige hover:text-cetaceanBlue rounded">
                    <a href="{{ route('reservations.index') }}"
                        class="block py-2 px-3 font-body font-bold rounded">Home</a>
                </li>
                <li class="border-t md:border-none hover:bg-beige hover:text-cetaceanBlue rounded">
                    <a href="{{ url('/menu-items') }}" class="block py-2 px-3 font-body font-bold rounded">Menu</a>
                </li>
                <li class="border-t md:border-none hover:bg-beige hover:text-cetaceanBlue rounded">
                    <a href="{{ url('/contact') }}"
                        class="block py-2 px-3 font-body font-bold rounded hover:text-white hover:border-beige">Contact</a>
                </li>
            </ul>
        </div>
    </div>
</nav>

<script>
    // Keep the JavaScript logic for the hamburger menu
    function navbarExtend() {
        console.log("Navbar toggle triggered");
        // Get the element using its ID since it's now in the static DOM
        const navbar = document.getElementById("navbarExtend");
        if (!navbar) return;
        navbar.classList.toggle("hidden");
    }

    // Attach event listener to the element now present in the static DOM
    document.addEventListener('DOMContentLoaded', () => {
        const hamburger = document.getElementById("hamburger");
        if (hamburger) {
            hamburger.addEventListener("click", navbarExtend);
        }
    });
</script>