using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "IntegratorOrDifferentiatorEntityData")]
	public class IntegratorOrDifferentiatorEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "IntegratorOrDifferentiator";
		public override dynamic Realm => Data.Realm;

		public IntegratorOrDifferentiatorEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

