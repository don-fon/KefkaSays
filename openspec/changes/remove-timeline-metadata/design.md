## Design

The timeline file is identified by its path and content, not by embedded metadata. Session replay continues to store and reload a full config snapshot; tests verify that snapshot through functional fields instead of metadata.
