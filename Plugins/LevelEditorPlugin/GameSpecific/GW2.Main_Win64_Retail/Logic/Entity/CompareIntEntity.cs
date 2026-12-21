using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CompareIntEntityData")]
	public class CompareIntEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "CompareInt";
		public override dynamic Realm => Data.Realm;

		public CompareIntEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

