@extends('layouts.app')
@section('content')
<main class="relative top-10 bottom-0 flex flex-col items-center justify-between">
    <div class="border-2 border-beige" id="news"><img src="storage/extra_update_images/banner1.png" id="newsImage" loading="auto" alt="Banner" class="w-3xl h-auto m-2"></div>

    <form action="searchMenu" id="searchForm" class="flex border border-beige rounded-2xl p-1 w-full items-center justify-center mt-10 mb-10 mx-10">
        <select
            id="category"
            name="category"
            class="rounded-l-lg bg-cetaceanBlue w-1/5 p-3"
        >
            <option value="">All Categories</option>
            <option value="lunch">Lunch</option>
            <option value="dinner">Dinner</option>
            <option value="dessert">Dessert</option>
            <option value="snack">Snacks</option>
            <option value="drinks">Drinks</option>
            <option value="delicacy">Delicacies</option>
        </select>

        <input
            type="text"
            id="searchInput"
            name="search"
            placeholder="Search for a dish..."
            class="w-3/5 p-3 focus:outline-none"
        >

        <button
            type="submit"
            class="bg-cetaceanBlue rounded-r-lg w-1/5 p-3 hover:bg-beige hover:text-cetaceanBlue"
        >
            Search
        </button>
        
    </form>

    <div class="mx-2 mb-20" id="menuContainer">
        <h2 class="text-3xl font-bold font-heading mt-2 mb-4 text-center">Lunch Menu</h2>
        <div id="itemsMenuLunch" class="grid gap-2 xl:grid-cols-3 lg:grid-cols-3 md:grid-cols-12 sm:grid-cols-12"></div>

        <h2 class="text-3xl font-bold font-heading mt-2 mb-4 text-center">Dinner Menu</h2>
        <div id="itemsMenuAvondeten" class="grid gap-2 xl:grid-cols-3 lg:grid-cols-3 md:grid-cols-12 sm:grid-cols-12"></div>

        <h2 class="text-3xl font-bold font-heading mt-2 mb-4 text-center">Dessert Menu</h2>
        <div id="itemsMenuDessert" class="grid gap-2 xl:grid-cols-3 lg:grid-cols-3 md:grid-cols-12 sm:grid-cols-12"></div>

        <h2 class="text-3xl font-bold font-heading mt-2 mb-4 text-center">Snack Menu</h2>
        <div id="itemsMenuSnack" class="grid gap-2 xl:grid-cols-3 lg:grid-cols-3 md:grid-cols-12 sm:grid-cols-12"></div>

        <h2 class="text-3xl font-bold font-heading mt-2 mb-4 text-center">Side Dish Menu</h2>
        <div id="itemsMenuBijgerecht" class="grid gap-2 xl:grid-cols-3 lg:grid-cols-3 md:grid-cols-12 sm:grid-cols-12"></div>

        <h2 class="text-3xl font-bold font-heading mt-2 mb-4 text-center">Delicacy Menu</h2>
        <div id="itemsMenuDelicatesse" class="grid gap-2 xl:grid-cols-3 lg:grid-cols-3 md:grid-cols-12 sm:grid-cols-12"></div>

        <h2 class="text-3xl font-bold font-heading mt-2 mb-10 text-center">Drinks Menu</h2>
        <div id="itemsMenuDrinken" class="grid gap-2 xl:grid-cols-3 lg:grid-cols-3 md:grid-cols-12 sm:grid-cols-12"></div>
    </div>


</main>
@endsection
