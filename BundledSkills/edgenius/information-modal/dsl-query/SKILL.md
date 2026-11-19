---
name: edgenius-information-modal-dsl-query
description: How to query Edgenius/Ability Information Model object models, references, and properties using the Information Model DSL query endpoint, including common patterns for tree retrieval, filtering, and property projection.
version: 1.0.0
trigger: Use when the user needs to query, filter, or retrieve object models, references, or properties from the Edgenius Information Model, including device trees, property lookups, or DSL query syntax help.
license: internal
author: edgenius-core
categories:
  - information-model
  - edgenius
tags:
  - dsl
  - query
  - gremlin
---

## When to use this

Any time you need to read object models, their relationships, or specific properties from the Information Model - rather than fetching objects one by one via individual REST calls. If you expect more than one entity back, use DSL; it is explicitly faster than individual calls for multi-entity results.

Endpoint: `POST /query` on the Information Model API.

## Core structure of a query

A query is a chain of steps:

1. **Start** with `models(...)` - optionally filtered by model name(s)
2. **Filter** down with predicates (`ofType`, `hasObjectId`, `hasProperty`, etc.)
3. **Traverse** relationships if needed (`outReference()`, `inReference()`, etc.)
4. **Select/project** what to return (`withProperties(...)`, `selectModels()`, `selectReferences()`)

Minimal example - all objects of a type under a model:

```
models('abb.ability.device').ofType('abb.motor@1')
```

## Most common patterns

**Get one object by ID:**

```
models('abb.ability.device').hasObjectId('c6913808-c75b-41b9-8d7f-c858e99b60e7')
```

**Batch load multiple objects by ID (across models):**

```
models('abb.ability.device', 'abb.ability.configuration').hasObjectId(within('id1', 'id2', 'id3'))
```

**Filter by a property value and return only specific properties:**

```
models('abb.ability.device').hasProperty('deviceId', 'Device 1.1.0').withProperties('deviceId', 'location.latitude', 'location.longitude')
```

Important: `hasProperty` needs the fully-qualified property name (e.g. `foo.bar`, not just `foo`). To filter by a namespace prefix instead, use `hasPropertyWith('foo')`.

**Get a nested (multi-level) property:**

```
models('abb.ability.configuration').hasObjectId('e05859e5-fc30-41ae-b53d-d8b8d73e419d').withProperties('settings.AnalogInput.Input1.mod3T2Val1.nested')
```

Note the `.nested` suffix - required whenever the property path goes more than one level deep.

**Retrieve a full tree in one call (recursive hierarchy):**

```
models('abb.ability.device').hasObjectId('184ba1a4-93f1-424a-9453-b5a38c9f244b').repeat(outReference().isHierarchical(true).toModel()).until(not(outReference())).union(selectModels(), selectReferences())
```

This walks down via hierarchical outgoing references until there are none left, returning both the models and the reference edges connecting them - the standard way to get a full device/asset tree.

**Walk all devices attached to an edge:**

```
models().hasObjectId('{edgeId}').repeat(outReference().toModel()).until(not(outReference()))
```

**Walk both directions from a mid-level node (e.g. edge <- module -> devices):**

```
models('abb.ability.device').ofType('{mid-level-type}').hasName('referenceModule').union(outReference().toModel().withProperties(), outReference().fromModel().withProperties(), inReference().fromModel(), bothReferences().selectReferences())
```

## Key building blocks (quick reference)

- `ofType(value)` / `ofType(predicate)` - filter by type
- `hasObjectId(value|predicate)` - filter by object ID
- `hasProperty(name, value|predicate)` - filter by a specific property (fully-qualified name required)
- `ownedBy(ownerId)` - filter by owner
- `hasTags(tag...)` - filter by tags
- `range(low, high)` / `limit(n)` - pagination/slicing
- `outReference(name...)` / `inReference(name...)` / `bothReferences(name...)` - traverse relationships
- `withProperties(name...)` - project only specific properties (omit to get everything)
- `orderByProperty`, `orderByName`, `orderByLastModified`, etc. - ordering (top-level properties only, not nested)

Predicates usable almost everywhere a value is accepted: `eq`, `neq`, `lt`, `lte`, `gt`, `gte`, `within`, `without`, `startingWith`, `endingWith`, `containing`.

## Gotchas worth knowing before you write a query

- **Backslash escaping**: a single literal backslash (`\`) stored in a property value must be written as four backslash characters (`\\\\`) in the DSL query string -- the value is escaped once for the string literal, then escaped again ("double escaping"). Writing only two backslashes (`\\`) will not match. See `references/dsl-full-reference.md` for a fully worked example. This trips people up constantly.
- **Nested properties can't be ordered**: `orderBy*` constructs only work on top-level properties.
- **`hasProperty` vs `hasPropertyWith`**: exact fully-qualified name vs. namespace prefix match - using the wrong one silently returns nothing, not an error.
- **Omitting `withProperties()` returns everything** - fine for exploration, but noisy/slow for production queries on objects with many properties; always project explicitly once you know what you need.
- **`isHierarchical(true)` matters for tree walks** - without it, `repeat(outReference()...)` may follow non-hierarchical references too and return a messier structure than intended.

## Full construct and predicate catalog

For the complete list of traversal/filter/selector/branch/order constructs and all supported predicates with examples, see `references/dsl-full-reference.md`.
