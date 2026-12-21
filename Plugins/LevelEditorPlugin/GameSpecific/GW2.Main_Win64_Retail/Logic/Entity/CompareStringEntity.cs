using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CompareStringEntityData")]
	public class CompareStringEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "CompareString";
		public override dynamic Realm => Data.Realm;

		public CompareStringEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

