using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "ScriptEntityData")]
	public class ScriptEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Script";
		public override dynamic Realm => Data.Realm;

		public ScriptEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

