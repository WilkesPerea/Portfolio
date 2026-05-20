@extends('layouts.app')
@section('title')
    Home
@endsection

@section('content')
<div class="w-full h-screen overflow-hidden flex items-center justify-center relative">
  <video src="{{asset('storage/videos/Bench.mp4')}}" autoplay muted loop class="absolute inset-0 h-full w-full object-cover"></video>

  <div class="absolute inset-0 bg-cetaceanBlue/60 flex flex-col items-center justify-center text-center px-4">
    <h1 class="text-5xl md:text-7xl font-bold text-beige mb-6">Welkom bij Hollow's Diner</h1>
    <p class="text-beige text-lg md:text-2xl mb-8 max-w-2xl">Ervaar de perfecte mix van smaak en sfeer in ons unieke diner. Reserveer nu uw tafel en geniet van een onvergetelijke culinaire reis!</p>
    <a href="{{ route('reservations.create') }}" class="bg-roseWood text-beige font-bold py-3 px-6 rounded hover:bg-darkRoseWood transition duration-300">Boek een tafel</a>

    <div class="relative top-30 w-full">
      <div class="grid grid-cols-1 md:grid-cols-3 gap-6 max-w-4xl mx-auto">
        <div class="text-center">
          <h3 class="font-bold text-3xl mb-2">🍽️ Culinair</h3>
          <p class="text-xl">Authentieke gerechten bereid met verse, kwaliteitsingrediënten</p>
        </div>
        <div class="text-center">
          <h3 class="font-bold text-3xl mb-2">🎭 Sfeer</h3>
          <p class="text-xl">Vintage ambiance met een modern tintje sinds 1950</p>
        </div>
        <div class="text-center">
          <h3 class="font-bold text-3xl mb-2">👥 Gezelligheid</h3>
          <p class="text-xl">Een gastvrije ruimte voor families, vrienden en feestjes</p>
        </div>
      </div>
    </div>
  </div>


</div>

@endsection
