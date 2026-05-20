# Beginner Glossary

## Animator

Unity component that plays animation states using an Animator Controller.

## Animator Controller

A state machine asset that decides which animation clip plays based on parameters and transitions.

## Collider

A shape used by Unity physics to detect contact, overlap, or triggers.

## Coroutine

A Unity method that can pause and continue later using `yield return`. Often used for delays.

## Event

A call that happens when something occurs, such as a button click, animation moment, collision, or network message.

## Hitbox

An attacking collider. If it overlaps a valid target while active, it can deal damage.

## Hitstop

A short freeze or pause after impact that makes hits feel stronger. Planned future improvement.

## Hurtbox

The area of a character that can be hit.

## Layer

A Unity category used by rendering, physics, and collision filtering.

## NetworkObject

Netcode component that gives an object network identity.

## Prefab

A reusable saved GameObject. Spawning a player usually means instantiating a prefab.

## Rigidbody

Unity physics component that allows forces, velocity, collision, and trigger interactions.

## Root Motion

Movement that comes from animation clips instead of direct script movement.

## RPC

Remote Procedure Call. A method call sent across the network.

## State Machine

A system with defined states and transitions. Animator Controllers are state machines.

## Tag

A simple label assigned to GameObjects. This project uses tags like `Player` and `Shield`.

