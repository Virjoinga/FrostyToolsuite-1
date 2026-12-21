using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SchematicTreeEntityData")]
	public class SchematicTreeEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SchematicTree";
		public override dynamic Realm => Data.Realm;

		public SchematicTreeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

