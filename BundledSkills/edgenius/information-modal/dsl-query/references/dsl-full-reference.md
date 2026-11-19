# Information Model DSL - Full Construct and Predicate Reference

Source: Ability APIs documentation, Information Model DSL Queries page.

Note: object IDs, tenant IDs, and property values in the examples below are the vendor documentation's own illustrative sample data, not live production data.

## Overview

Each query can return models, references, or both. Models and references encountered during traversal are obtained via `selectModels` or `selectReferences`. By default all properties are returned with each model; use `withProperties` to restrict to specific ones.

Endpoint: `POST /query` on the Information Model API.

## Escaping tip

A single literal backslash (`\`) stored in a property value must be written as **four** backslash characters in the DSL query string -- it is escaped once as a string literal, then escaped again ("double escaping"). Writing only two backslashes will not match.

Example property (one literal backslash in the stored value):
```json
{ "browseName": { "value": "some\path" } }
```
Query it with (four backslash characters, representing that one stored backslash):
```
models(...).hasProperty("browseName", "some\\\\path")
```

## Traversals

Moves to a different element (model or reference).

### From a model
- `inReference(name...)` - move to incoming references (parents) given reference names.
- `outReference(name...)` - move to outgoing references (children) given reference names.
- `bothReferences(name...)` - move to both incoming and outgoing references given names.
- `otherModels(modelDefinitionId...)` - move to other models belonging to the same object, given model definition identifiers.

### From a reference
- `fromModel` - move to the model this reference originates from.
- `toModel` - move to the model this reference points to.
- `bothModels` - move to both models (origin and destination).

## Filters

Return a subset of results based on a condition. See Predicates section for predicate functions.

### From a model
- `hasObjectId(value)` / `hasObjectId(predicate)` - match object identifier.
- `hasName(value)` / `hasName(predicate)` - match object name.
- `ofType(value)` / `ofType(predicate)` - match object type.
- `ofTenant(tenantID)` / `ofTenant(predicate)` - match tenant ID.
- `ownedBy()` - object has an owner.
- `ownedBy(ownerId)` - owner matches value.
- `ownedBy(ownerId, path)` - ownerId and path both match.
- `ownedBy(predicate)` - predicate evaluates true for owner.
- `ownedBy(ownerId, predicate)` - ownerId matches AND predicate true for path.
- `ownedBy(predicate[ownerId], predicate[path])` - both predicates evaluate true.
- `hasTags(tag1[, tag2, ...])` - tags match given values.
- `hasTags(predicate)` - predicate evaluates true for tags.
- `hasProperty(name)` - property matches (fully qualified name required; see note below).
- `hasProperty(propertyName, value)` - property exists and value matches (fully qualified name required).
- `hasProperty(propertyName, predicate)` - property exists and predicate evaluates true (fully qualified name required).
- `hasPropertyWith(namespace)` - property starts with given namespace value (use this for non-fully-qualified / namespaced filtering).
- `range(lowIndex, highIndex)` - slice result as 0-based array. `range(2,5)` returns objects 3-5. `range(2,-1)` returns all from index 3 onward (highIndex -1 means "to the end").
- `limit(subresultSize)` - first N objects, equivalent to `range(0, subresultSize)`.

Note on `hasProperty`: given
```yaml
properties:
  foo:
    bar: { dataType: string }
    foobar: { dataType: number }
```
you can filter by `foo.bar` or `foo.foobar`, but not by `foo` alone - use `hasPropertyWith('foo')` for that.

### From a reference
- `isContainment(bool)` - containment attribute matches.
- `isHierarchical(bool)` - hierarchical attribute matches.
- `hasReferenceId(referenceId)` / `hasReferenceId(predicate)` - identifier matches.
- `hasAttribute(name)` - user-defined attribute matches.
- `hasAttribute(name, value)` - attribute exists and value matches.
- `hasAttribute(name, predicate)` - attribute exists and predicate evaluates true.

## Selectors

Select part of a model/reference or a traversal.

### From a model
- `withProperties(names...)` - include only named properties (fully qualified names). Final step.
- `withProperties(names...nested)` - include nested/multi-level properties, name must end in `.nested`. Final step.

### From any step
- `selectModels()` - flat list of unique models encountered. Model filters can still be applied to this list.
- `selectReferences()` - flat list of unique references encountered. Final step - no reference filters after this.

## Branch

- `union(steps...)` - combine results of arbitrary steps. A union of differently-typed steps (models + references) is a final step.

## Order

Note: nested properties cannot be used for ordering - `orderBy*` only works on top-level properties.

- `orderByProperty(name, asc)` - order by named property, true=ascending.
- `orderByName(asc)` - order by name.
- `orderByModel(asc)` - order by model.
- `orderByType(asc)` - order by type.
- `orderByLastModified(asc)` - order by last modified date.
- `orderBy(ascOnObjectId)` - order by objectId.
- `orderBy(ascOnObjectId, ascOnModel)` - order by objectId then model.

## Built-in Gremlin steps

Taken as-is from Apache TinkerPop; applicable broadly.

- `and(traversal...)` - all provided traversals must yield a result.
- `or(traversal...)` - at least one traversal must yield a result.
- `not(traversal)` - removes objects where the traversal yields nothing.
- `where(traversal)` - filters current object based on itself.
- `repeat(traversal)` - loop over a traversal with a break predicate.
- `until(predicate/traversal)` - modulator for `repeat`.
- `emit(predicate/traversal)` - modulator for `repeat`.
- `times(number)` - counts loop iterations.
- `count` - counts total objects in result set.

### Examples
```
models().union(hasName(gte('Pump')).and(hasName(lt('Pump~'))))
models().union(hasName(gte('Pump')).and(hasName(lt('Pump~'))).withProperties())
models().where(hasName(eq('edgerouter')))
```

## Predicates

A predicate is a function that returns true/false given an incoming object. Used only where a step accepts a predicate (e.g. second arg of `hasAttribute`). Predicates support constant values only.

- `eq(object)` - equal to provided object?
- `neq(object)` - not equal?
- `lt(string/number)` - less than?
- `lte(string/number)` - less than or equal?
- `gt(string/number)` - greater than?
- `gte(string/number)` - greater than or equal?
- `within(objects...)` - is incoming object in the provided array?
- `without(objects...)` - is incoming object NOT in the provided array?
- `startingWith(string)` - string starts with provided value?
- `endingWith(string)` - string ends with provided value?
- `containing(string)` - string contains provided value?

### Examples
```
models().otherModels(startingWith('abb.edge'))
models().otherModels(endingWith('application'))
models().union(hasName(gte('abb.edge')).and(hasName(lt('abb.edge~'))).withProperties())
models().otherModels(containing('configuration'))
```

## Supported query shapes (canonical forms)

- `models('{modelName}')` - filter by model name(s). `models()` with no args = all models.
- `models('{modelName}').ofType('{typeName}')` - filter by model + type (format `typeId@majorVersion`). Supports lists for both.
- `models('{modelName}').hasProperty('{propertyName}', '{propertyValue}').withProperties('{propertyName}')` - filter by property value, project specific properties. Use full path excluding `properties` (e.g. `category.propertyName`).
- `models('{modelName}').hasObjectId('{objectId}').withProperties('{propA.propB.nested}')` - filter by model + objectId, project nested property (note `.nested` suffix and omission of `properties` prefix).
- `models('{modelName}').otherModels(predicate)` - filter by model name, return related object models of other model definitions on the same object.
- `models('{modelName}').ofType('{type@version}').outReference().toModel()` - filter by model/type, follow outgoing references to their target models.
- `models('{modelName}').hasObjectId('{objectId}')` - single object by model + objectId. Omitting the model name (`models().hasObjectId(...)`) returns all related object models regardless of model.
- `models('{modelName}').hasObjectId(within('{id1}','{id2}'))` - batch load multiple instances at once (list of model IDs x list of GUIDs -> list of matching instances).
- `models('{modelName}').hasObjectId('{objectId}').outReference('{referenceName}').toModel()` - first-level referenced object models via a named reference.
- `models('{modelName}').hasObjectId('{objectId}').repeat(outReference().isHierarchical(true).toModel()).until(not(outReference())).union(selectModels(),selectReferences())` - full recursive tree retrieval from a root node, including reference edges.

## Multilayer / hierarchy retrieval patterns

- `models('{edge-modelName}').ofType('{edge type def}').outReference().toModel()` - immediate (first-level) out-referenced children from an edge type.
- `models('{edge-modelName}').ofType('{edge type def}').repeat(outReference().toModel()).until(not(outReference()))` - all descendants (e.g. all devices attached to an edge), top to bottom.
- `models().hasObjectId('{edgeId}').repeat(outReference().toModel()).until(not(outReference()))` - same, starting from a known edge ID instead of model/type.
- `models('{edge-modelName}').ofType('{edge type def}').repeat(outReference().toModel()).until(not(outReference())).union(selectModels())` - collect all level data from edge down to device level.
- `models('{device-modelName}').ofType('{mid-level type def}').hasName('referenceModule').union(outReference().toModel().withProperties(), outReference().fromModel().withProperties(), inReference().fromModel())` - bottom-to-top walk, collecting all levels up to the top edge.
- `models('{device-modelName}').ofType('{mid-level type def}').hasName('referenceModule').union(outReference().toModel().withProperties(), outReference().fromModel().withProperties(), inReference().fromModel(), bothReferences().selectReferences())` - middle-outward walk in both directions (e.g. Edge <- ReferenceModule -> Devices), including the reference edges themselves.

## Worked examples with real responses

### Example: single object, all properties returned (no withProperties specified)
Query:
```
models('abb.robotics.masterData').hasObjectId('6a3d0a20-06ce-425a-bb62-655b9eaec088')
```
Returns the full object with all its properties since `withProperties` was omitted.

### Example: recursive tree with references
Query:
```
models('abb.robotics.masterData').hasObjectId('feddafcd-54c0-1eb0-d4c4-73e90fabad4c').repeat(outReference().isHierarchical(true).toModel()).until(not(outReference())).union(selectModels(), selectReferences())
```
Returns both the model objects at every level of the tree AND the reference objects connecting them (each reference includes `referenceId`, `from`, `to`, `isHierarchical`, `isContainment`, `name`).

### Example: filter by property, project specific flat properties
Query:
```
models('abb.robotics.masterData').hasProperty('webConfigAddressId', '98238977').withProperties('internalReference', 'contractReference', 'validDate.to')
```
Returns only objects matching the property filter, with only the three requested properties included (others omitted entirely, even the matched filter property if not in the withProperties list).

### Example: nested property projection
Query:
```
models('abb.ability.configuration').hasObjectId('e05859e5-fc30-41ae-b53d-d8b8d73e419d').withProperties('settings.AnalogInput.Input1.mod3T2Val1.nested')
```
Returns the object with only the specified nested property path populated.
